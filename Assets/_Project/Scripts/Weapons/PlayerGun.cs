using LastResistance.Combat;
using LastResistance.Core;
using LastResistance.Health;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastResistance.Weapons
{
    /// <summary>
    /// Menembak senjata tembak aktif ke arah kursor (GDD A.4), reload manual (R) atau otomatis saat magazine habis,
    /// reload batal saat ganti senjata atau terkena serangan. Saat melee aktif, klik kiri melakukan melee.
    /// Cadangan J menembak ke arah hadap karakter (GDD 6.1).
    /// </summary>
    public class PlayerGun : MonoBehaviour, ICheckpointState
    {
        [SerializeField] PlayerWeapons weapons;
        [SerializeField] CharacterData character;
        [SerializeField] PlayerFacing facing;
        [SerializeField] PlayerHealth health;
        [SerializeField] PlayerAnimator playerAnimator;
        [SerializeField] MeleeAttack melee;

        [Header("Visual (badan atas bidik 5 arah)")]
        [Tooltip("Titik asal arah bidik (bahu, digerakkan ShoulderAnchor)")]
        [SerializeField] Transform aimPivot;
        [SerializeField] ShoulderAnchor anchor;
        [Tooltip("Badan atas yang memegang senjata, anak objek Visual (ikut dibalik), dipasang di atas layer kaki")]
        [SerializeField] SpriteRenderer upperBody;
        [Tooltip("Kedipan kebal setelah terkena serangan: badan atas ikut berkedip")]
        [SerializeField] DamageFlash damageFlash;
        [Tooltip("Ujung laras, anak badan atas; posisinya diganti tiap arah bidik")]
        [SerializeField] Transform muzzle;
        [SerializeField] SpriteRenderer muzzleFlash;
        [Tooltip("Cahaya 2D kilatan moncong (opsional)")]
        [SerializeField] Behaviour muzzleLight;
        [Tooltip("Lama kilatan moncong tampil, detik (usulan)")]
        [SerializeField] float muzzleFlashTime = 0.05f;
        [Tooltip("Batas sudut (derajat dari mendatar) pindah ke pose diagonal (usulan, BACA_DULU sprite bidik)")]
        [SerializeField] float diagonalFrom = 22.5f;
        [Tooltip("Batas sudut (derajat dari mendatar) pindah ke pose lurus atas/bawah (usulan)")]
        [SerializeField] float verticalFrom = 67.5f;
        [Tooltip("Hentakan badan atas ke belakang saat menembak, piksel (usulan)")]
        [SerializeField] int recoilPixels = 1;
        [Tooltip("Lama hentakan, detik (usulan)")]
        [SerializeField] float recoilTime = 0.06f;

        [Header("Peluru")]
        [SerializeField] Projectile projectilePrefab;
        [Tooltip("Layer yang menghentikan peluru: tanah dan musuh")]
        [SerializeField] LayerMask hitMask;

        InputAction fireAction, reloadAction;
        float nextFireTime;
        float reloadEndTime;
        float flashUntil;

        public bool IsReloading { get; private set; }
        /// <summary>0..1 kemajuan reload (untuk bar reload).</summary>
        public float ReloadProgress => !IsReloading ? 0f : 1f - Mathf.Clamp01((reloadEndTime - Time.time) / CurrentReloadTime);
        public Vector2 AimDirection { get; private set; } = Vector2.right;

        float CurrentReloadTime => weapons.ActiveRanged != null ? weapons.ActiveRanged.data.reloadTime : 1f;

        void Awake()
        {
            fireAction = InputSystem.actions.FindAction("Gameplay/Fire", true);
            reloadAction = InputSystem.actions.FindAction("Gameplay/Reload", true);
        }

        void OnEnable()
        {
            weapons.ActiveSlotChanged += CancelReload;
            health.Damaged += OnDamaged;
        }

        void OnDisable()
        {
            weapons.ActiveSlotChanged -= CancelReload;
            health.Damaged -= OnDamaged;
        }

        void OnDamaged(int _) => CancelReload();

        void Update()
        {
            var slot = weapons.ActiveRanged;
            bool keyboardFire = fireAction.activeControl != null && fireAction.activeControl.device is Keyboard;

            // Arah bidik: ke kursor; tembakan dari J ke arah hadap.
            Vector2 toCursor = facing.CursorWorldPosition - (Vector2)aimPivot.position;
            AimDirection = keyboardFire || toCursor.sqrMagnitude < 0.01f ? new Vector2(facing.Direction, 0f) : toCursor.normalized;

            if (playerAnimator != null) playerAnimator.SetArmed(slot != null);
            // Badan atas bersenjata tampil hanya saat badan memakai pose bersenjata (bukan saat melee, terkena serangan, mati, dst.).
            bool armedPose = slot != null && (playerAnimator == null || playerAnimator.ShowsGunArm);
            upperBody.enabled = armedPose && (damageFlash == null || !damageFlash.Hidden);
            if (slot != null) UpdateAimPose(slot.data);
            muzzleFlash.enabled = Time.time < flashUntil && armedPose;
            if (muzzleLight != null) muzzleLight.enabled = muzzleFlash.enabled;

            if (playerAnimator != null && playerAnimator.BlocksActions) { facing.SetForceCursor(false); return; } // mati/bangun

            // Inventory terbuka: klik kiri dipakai memilih dan menyeret item, jadi tidak menembak (GDD 6.6). Reload tetap jalan.
            if (LastResistance.UI.InventoryPanel.IsOpen)
            {
                facing.SetForceCursor(false);
                if (IsReloading && slot != null && Time.time >= reloadEndTime) FinishReload(slot);
                return;
            }

            if (slot == null)
            {
                facing.SetForceCursor(false);
                if (fireAction.WasPressedThisFrame()) melee.TryAttack(); // slot melee aktif: klik kiri = melee
                return;
            }

            if (!keyboardFire) facing.SetForceCursor(fireAction.IsPressed());

            if (IsReloading)
            {
                if (Time.time >= reloadEndTime) FinishReload(slot);
                return;
            }

            if (reloadAction.WasPressedThisFrame()) TryStartReload(slot);

            bool wantsFire = slot.data.automatic ? fireAction.IsPressed() : fireAction.WasPressedThisFrame();
            if (wantsFire && Time.time >= nextFireTime)
            {
                if (slot.ammoInMagazine > 0) Shoot(slot, keyboardFire);
                else if (weapons.GetReserve(slot.data.ammoType) > 0) TryStartReload(slot);
                else { GameAudio.Play(SfxId.GunEmpty); nextFireTime = Time.time + slot.data.fireInterval; }
            }
        }

        // Badan atas memilih 1 dari 5 pose bidik (atas, diagonal atas, depan, diagonal bawah, bawah) dari sudut kursor,
        // dibulatkan per 45 derajat. Badan selalu menghadap arah hadap; jika kursor di belakang (berlari menjauhi kursor
        // tanpa menembak) dipakai tinggi bidik yang sama ke depan. Saat menembak badan berbalik ke kursor (GDD A.4).
        // Peluru tetap keluar ke arah kursor yang tepat, bukan ke arah pose.
        static readonly float[] PoseAngles = { 90f, 45f, 0f, -45f, -90f };
        float recoilUntil;

        public int AimPose { get; private set; } = 2;

        void UpdateAimPose(RangedWeaponData d)
        {
            Vector2 dir = AimDirection;
            float elevation = Mathf.Atan2(dir.y, Mathf.Abs(dir.x)) * Mathf.Rad2Deg;
            AimPose = elevation > verticalFrom ? 0 : elevation > diagonalFrom ? 1 : elevation >= -diagonalFrom ? 2
                    : elevation >= -verticalFrom ? 3 : 4;

            if (d.aimSprites != null && AimPose < d.aimSprites.Length && d.aimSprites[AimPose] != null)
                upperBody.sprite = d.aimSprites[AimPose];

            // Ikut naik-turun badan (napas, langkah) + hentakan ke belakang sesaat setelah menembak (sumbu lokal: menghadap kanan).
            if (anchor != null) anchor.Apply();
            Vector2 offset = new Vector2(0f, anchor != null ? anchor.Bob : 0f);
            if (Time.time < recoilUntil)
            {
                float a = PoseAngles[AimPose] * Mathf.Deg2Rad;
                offset -= new Vector2(Mathf.Round(Mathf.Cos(a)), Mathf.Round(Mathf.Sin(a))) * (recoilPixels / 32f);
            }
            upperBody.transform.localPosition = offset;

            Vector2 m = d.aimMuzzles != null && AimPose < d.aimMuzzles.Length ? d.aimMuzzles[AimPose] : Vector2.zero;
            muzzle.localPosition = new Vector3(m.x, m.y, muzzle.localPosition.z);
            muzzle.localRotation = Quaternion.Euler(0f, 0f, PoseAngles[AimPose]); // kilatan moncong searah laras
        }

        void Shoot(RangedWeaponSlot slot, bool keyboardFire)
        {
            var d = slot.data;
            slot.ammoInMagazine--;
            nextFireTime = Time.time + d.fireInterval;
            if (!keyboardFire) facing.FaceCursorFor(d.fireInterval);
            UpdateAimPose(d); // badan bisa baru berbalik ke kursor: ganti pose dulu agar peluru keluar dari laras yang benar
            recoilUntil = Time.time + recoilTime;

            int damage = GameRound.ToInt(d.damagePerProjectile * character.rangedDamageMultiplier);
            float range = d.range * character.rangedRangeMultiplier;
            // Arah peluru: dari ujung laras ke kursor (kursor terlalu dekat atau di belakang laras: arah bidik dari bahu).
            Vector2 shotDir = AimDirection;
            Vector2 fromMuzzle = facing.CursorWorldPosition - (Vector2)muzzle.position;
            if (!keyboardFire && fromMuzzle.sqrMagnitude > 0.25f && Vector2.Dot(fromMuzzle, AimDirection) > 0f) shotDir = fromMuzzle.normalized;
            float baseAngle = Mathf.Atan2(shotDir.y, shotDir.x) * Mathf.Rad2Deg;
            for (int i = 0; i < d.projectilesPerShot; i++)
            {
                float t = d.projectilesPerShot == 1 ? 0.5f : i / (float)(d.projectilesPerShot - 1);
                float a = (baseAngle + Mathf.Lerp(-d.spreadAngle * 0.5f, d.spreadAngle * 0.5f, t)) * Mathf.Deg2Rad;
                var p = Instantiate(projectilePrefab, muzzle.position, Quaternion.identity);
                p.Launch(new Vector2(Mathf.Cos(a), Mathf.Sin(a)), d.projectileSpeed, range, damage, hitMask);
            }
            flashUntil = Time.time + muzzleFlashTime;
            GameAudio.PlayClip(d.fireSound);
            weapons.NotifyChanged();

            if (slot.ammoInMagazine == 0) TryStartReload(slot); // reload otomatis saat magazine habis
        }

        void TryStartReload(RangedWeaponSlot slot)
        {
            if (IsReloading || slot.ammoInMagazine >= slot.data.magazineSize) return;
            if (weapons.GetReserve(slot.data.ammoType) <= 0) return;
            IsReloading = true;
            reloadEndTime = Time.time + slot.data.reloadTime;
            GameAudio.PlayClip(slot.data.reloadSound);
            weapons.NotifyChanged();
        }

        void FinishReload(RangedWeaponSlot slot)
        {
            IsReloading = false;
            int need = slot.data.magazineSize - slot.ammoInMagazine;
            slot.ammoInMagazine += weapons.TakeAmmo(slot.data.ammoType, need);
        }

        public void CancelReload()
        {
            if (!IsReloading) return;
            IsReloading = false;
            weapons.NotifyChanged();
        }

        public void SaveState() { }

        public void RestoreState()
        {
            IsReloading = false;
            nextFireTime = 0f;
        }
    }
}
