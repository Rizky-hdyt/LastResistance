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

        [Header("Visual")]
        [Tooltip("Titik putar lengan/senjata (sekitar bahu)")]
        [SerializeField] Transform aimPivot;
        [SerializeField] SpriteRenderer gunSprite;
        [SerializeField] Transform muzzle;
        [SerializeField] SpriteRenderer muzzleFlash;
        [Tooltip("Cahaya 2D kilatan moncong (opsional)")]
        [SerializeField] Behaviour muzzleLight;
        [Tooltip("Lama kilatan moncong tampil, detik (usulan)")]
        [SerializeField] float muzzleFlashTime = 0.05f;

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

            if (slot != null && slot.data != shownWeapon) ShowWeapon(slot.data);
            if (playerAnimator != null) playerAnimator.SetArmed(slot != null);
            // Lengan bidik tampil hanya saat badan memakai pose bersenjata (bukan saat melee, terkena serangan, mati, dst.).
            gunSprite.enabled = slot != null && (playerAnimator == null || playerAnimator.ShowsGunArm);
            if (slot != null) UpdateArmPose();
            muzzleFlash.enabled = Time.time < flashUntil && gunSprite.enabled;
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

        // Lengan + senjata dan posisi ujung laras mengikuti senjata yang dipegang (pistol, rifle, shotgun).
        RangedWeaponData shownWeapon;

        void ShowWeapon(RangedWeaponData d)
        {
            shownWeapon = d;
            if (d.heldSprite != null) gunSprite.sprite = d.heldSprite;
            muzzle.localPosition = new Vector3(d.muzzleOffset.x, d.muzzleOffset.y, muzzle.localPosition.z);
        }

        // Lengan berputar di bahu ke arah bidik. Jika kursor di belakang badan (berlari menjauhi kursor tanpa menembak),
        // lengan tetap mengarah ke depan: lengan depan tidak bisa menekuk ke belakang bahu. Saat menembak, badan
        // berbalik ke kursor (GDD A.4), jadi tembakan tetap ke arah kursor.
        LastResistance.Player.ShoulderAnchor anchor;

        void UpdateArmPose()
        {
            Vector2 dir = AimDirection;
            if (dir.x * facing.Direction < 0f) dir = new Vector2(facing.Direction, 0f);
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            aimPivot.rotation = Quaternion.Euler(0f, 0f, angle);
            aimPivot.localScale = new Vector3(1f, dir.x < 0f ? -1f : 1f, 1f); // senjata tidak terbalik saat membidik ke kiri
            // Bahu ikut sisi hadap pada frame yang sama (ShoulderAnchor memperbarui lagi di LateUpdate).
            if (anchor == null) anchor = GetComponent<LastResistance.Player.ShoulderAnchor>();
            if (anchor != null) anchor.Apply();
        }

        void Shoot(RangedWeaponSlot slot, bool keyboardFire)
        {
            var d = slot.data;
            slot.ammoInMagazine--;
            nextFireTime = Time.time + d.fireInterval;
            if (!keyboardFire) facing.FaceCursorFor(d.fireInterval);
            UpdateArmPose(); // badan bisa baru berbalik ke kursor: putar lengan dulu agar peluru keluar dari laras yang benar

            int damage = GameRound.ToInt(d.damagePerProjectile * character.rangedDamageMultiplier);
            float range = d.range * character.rangedRangeMultiplier;
            float baseAngle = Mathf.Atan2(AimDirection.y, AimDirection.x) * Mathf.Rad2Deg;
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
