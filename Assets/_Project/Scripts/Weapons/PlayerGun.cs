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
    /// Menembak senjata tembak aktif ke arah kursor, dibulatkan ke 5 arah: atas, serong atas, depan, serong bawah, dan bawah
    /// (bawah hanya saat di udara). Revisi 13 Desember 2026 (permintaan tim, sprite Rex ronde 2 punya pose tembak 4 arah):
    /// menggantikan aturan tembak horizontal 9 Desember. Reload manual (R) atau otomatis saat magazine habis, reload batal
    /// saat ganti slot atau terkena serangan. Saat melee aktif, klik kiri melakukan melee. Cadangan J menembak ke arah hadap;
    /// W menahan bidikan ke atas (serong saat bergerak), S ke serong bawah (lurus bawah saat di udara) (GDD 6.1).
    /// Karakter sprite badan penuh (craftpix Raider) tidak memakai badan atas terpisah: pose tembak dan reload dimainkan
    /// oleh <see cref="PlayerAnimator"/>.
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

        InputAction fireAction, reloadAction, climbAction;
        PlayerMovement movement;
        float nextFireTime;
        float reloadEndTime;
        int reloadStage; // bunyi reload terakhir: 0 mulai, 1 magazine masuk, 2 kokang
        float flashUntil;

        public bool IsReloading { get; private set; }

        /// <summary>Karakter pilihan: modifier damage dan jangkauan (PlayerCharacterApplier).</summary>
        public void SetCharacter(CharacterData c) => character = c;
        /// <summary>0..1 kemajuan reload (untuk bar reload).</summary>
        public float ReloadProgress => !IsReloading ? 0f : 1f - Mathf.Clamp01((reloadEndTime - Time.time) / CurrentReloadTime);
        public Vector2 AimDirection { get; private set; } = Vector2.right;

        float CurrentReloadTime => weapons.ActiveRanged != null ? weapons.ActiveRanged.data.reloadTime : 1f;

        void Awake()
        {
            fireAction = InputSystem.actions.FindAction("Gameplay/Fire", true);
            reloadAction = InputSystem.actions.FindAction("Gameplay/Reload", true);
            climbAction = InputSystem.actions.FindAction("Gameplay/Climb", false); // W/S: arah bidik tembakan J
            movement = GetComponent<PlayerMovement>();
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

            AimDirection = ComputeAim(keyboardFire);

            if (playerAnimator != null)
            {
                playerAnimator.SetArmed(slot != null);
                playerAnimator.Reloading = IsReloading;
            }
            // Badan atas bersenjata tampil hanya saat badan memakai pose bersenjata (bukan saat melee, terkena serangan, mati, dst.)
            // dan hanya untuk karakter yang punya sprite badan atas terpisah.
            bool armedPose = slot != null && (playerAnimator == null || playerAnimator.ShowsGunArm);
            bool splitBody = slot != null && HasAimSprites(slot.data);
            upperBody.enabled = armedPose && splitBody && (damageFlash == null || !damageFlash.Hidden);
            if (slot != null) UpdateAimPose(slot.data);
            // Revisi 14 Desember 2026: pose bidik mengikuti crosshair tanpa menunggu tembakan; tembakan keyboard (J) memakai W/S.
            if (keyboardFire && fireAction.WasPressedThisFrame()) facing.UseKeyboardAim();
            if (playerAnimator != null)
                playerAnimator.SetLiveAim(slot != null && facing.MouseAiming && !IsReloading && !LastResistance.UI.InventoryPanel.IsOpen, AimPose);
            // Animasi tembak sprite badan penuh sudah menggambar kilatan sendiri.
            bool shotAnim = playerAnimator != null && playerAnimator.IsShotPlaying;
            muzzleFlash.enabled = Time.time < flashUntil && slot != null && !shotAnim && (!splitBody || armedPose);
            if (muzzleLight != null) muzzleLight.enabled = Time.time < flashUntil && slot != null;

            if (playerAnimator != null && playerAnimator.BlocksActions) { facing.SetForceCursor(false); return; } // mati/bangun

            // Inventory terbuka: klik kiri dipakai memilih dan menyeret item, jadi tidak menembak (GDD 6.6). Reload tetap jalan.
            if (LastResistance.UI.InventoryPanel.IsOpen)
            {
                facing.SetForceCursor(false);
                if (IsReloading && slot != null) UpdateReload(slot);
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
                UpdateReload(slot);
                return;
            }

            if (reloadAction.WasPressedThisFrame()) TryStartReload(slot);

            bool wantsFire = slot.data.automatic ? fireAction.IsPressed() : fireAction.WasPressedThisFrame();
            if (wantsFire && Time.time >= nextFireTime)
            {
                if (slot.ammoInMagazine > 0) Shoot(slot, keyboardFire);
                else if (weapons.GetReserve(slot.ammo) > 0) TryStartReload(slot);
                else { GameAudio.Play(SfxId.GunEmpty); nextFireTime = Time.time + slot.data.fireInterval; }
            }
        }

        // Arah bidik mentah: dari bahu ke kursor, atau dari tombol W/S untuk tembakan J. Dibulatkan ke 5 pose di UpdateAimPose.
        Vector2 ComputeAim(bool keyboardFire)
        {
            if (keyboardFire)
            {
                float side = facing.Direction;
                float v = climbAction != null ? climbAction.ReadValue<float>() : 0f;
                bool moving = movement != null && Mathf.Abs(movement.Velocity.x) > 0.01f;
                bool air = movement != null && !movement.IsGrounded;
                if (v > 0.5f) return moving ? new Vector2(side, 1f) : Vector2.up;
                if (v < -0.5f) return air ? Vector2.down : new Vector2(side, -1f);
                return new Vector2(side, 0f);
            }
            Vector2 origin = aimPivot != null ? (Vector2)aimPivot.position : (Vector2)transform.position + Vector2.up * 0.5f;
            Vector2 d = facing.CursorWorldPosition - origin;
            if (d.sqrMagnitude < 0.0001f) return new Vector2(facing.CursorSide, 0f);
            if (Mathf.Abs(d.x) < 0.0001f) d.x = 0.0001f * facing.CursorSide;
            return d.normalized;
        }

        static bool HasAimSprites(RangedWeaponData d)
        {
            if (d.aimSprites == null) return false;
            foreach (var s in d.aimSprites) if (s != null) return true;
            return false;
        }

        // Pose bidik: 0 atas, 1 serong atas, 2 depan, 3 serong bawah, 4 bawah (hanya di udara; di tanah menjadi serong bawah).
        // Ujung laras tiap pose dari aimMuzzles (diukur dari sprite Rex ronde 2, BuildSpriteRonde2).
        static readonly float[] PoseAngles = { 90f, 45f, 0f, -45f, -90f };
        float recoilUntil;

        public int AimPose { get; private set; } = 2;

        void UpdateAimPose(RangedWeaponData d)
        {
            Vector2 dir = AimDirection;
            float elevation = Mathf.Atan2(dir.y, Mathf.Abs(dir.x)) * Mathf.Rad2Deg;
            AimPose = elevation > verticalFrom ? 0 : elevation > diagonalFrom ? 1 : elevation >= -diagonalFrom ? 2
                    : elevation >= -verticalFrom ? 3 : 4;
            if (AimPose == 4 && movement != null && movement.IsGrounded) AimPose = 3;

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
            // Peluru searah pose bidik, ke sisi hadap kursor. Shotgun menyebar di sekitar arah itu (Tabel Data 3).
            float pose = PoseAngles[AimPose];
            float baseAngle = AimDirection.x >= 0f ? pose : 180f - pose;
            if (playerAnimator != null) playerAnimator.PlayShot(d.fireInterval, AimPose);
            for (int i = 0; i < d.projectilesPerShot; i++)
            {
                float t = d.projectilesPerShot == 1 ? 0.5f : i / (float)(d.projectilesPerShot - 1);
                float a = (baseAngle + Mathf.Lerp(-d.spreadAngle * 0.5f, d.spreadAngle * 0.5f, t)) * Mathf.Deg2Rad;
                var p = Instantiate(projectilePrefab, muzzle.position, Quaternion.identity);
                p.Launch(new Vector2(Mathf.Cos(a), Mathf.Sin(a)), d.projectileSpeed, range, damage, hitMask);
                if (slot.special != null) p.SetSpecial(slot.special, d.automatic);
            }
            flashUntil = Time.time + muzzleFlashTime;
            GameAudio.Play(d.fireSfx);
            weapons.NotifyChanged();

            if (slot.ammoInMagazine == 0) TryStartReload(slot); // reload otomatis saat magazine habis
            if (slot.special != null) weapons.CheckSpecialEmpty(); // slot 2 kosong lagi saat amunisi khusus habis (GDD A.4)
        }

        void TryStartReload(RangedWeaponSlot slot)
        {
            if (IsReloading || slot.ammoInMagazine >= slot.data.magazineSize) return;
            if (weapons.GetReserve(slot.ammo) <= 0) return;
            IsReloading = true;
            reloadEndTime = Time.time + slot.data.reloadTime;
            reloadStage = 0;
            GameAudio.Play(SfxId.ReloadStart);
            weapons.NotifyChanged();
        }

        // Bunyi reload mengikuti lamanya (GDD 8.3): magazine lepas saat mulai, magazine masuk, lalu kokang menjelang senjata siap.
        void UpdateReload(RangedWeaponSlot slot)
        {
            if (reloadStage == 0 && ReloadProgress >= slot.data.reloadInsertAt) { reloadStage = 1; GameAudio.Play(SfxId.ReloadInsert); }
            if (reloadStage == 1 && Time.time >= reloadEndTime - slot.data.reloadDoneLead) { reloadStage = 2; GameAudio.Play(SfxId.ReloadDone); }
            if (Time.time >= reloadEndTime) FinishReload(slot);
        }

        void FinishReload(RangedWeaponSlot slot)
        {
            IsReloading = false;
            int need = slot.data.magazineSize - slot.ammoInMagazine;
            slot.ammoInMagazine += weapons.TakeAmmo(slot.ammo, need);
        }

        public void CancelReload()
        {
            if (!IsReloading) return;
            IsReloading = false;
            GameAudio.Play(SfxId.ReloadCancel);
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
