namespace LastResistance.Core
{
    /// <summary>Daftar efek suara (GDD 8.3). Klip setiap ID diatur di SoundLibrary.</summary>
    public enum SfxId
    {
        PlayerJump,
        PlayerLand,
        PlayerHit,
        PlayerDeath,
        MeleeSwing,
        MeleeHit,
        GunEmpty,
        BulletHit,
        ChestOpen,
        WeaponPickup,
        Checkpoint,
        MutantAlert,
        MutantAttack,
        MutantRage,
        MutantHit,
        MutantDeath,
        UiClick,
        UiGameOver,
        DebrisCrack,
        DebrisCrash,
        UiHover,
        UiPause,
        UiResume,
        MedkitStart,
        MedkitDone,
        MedkitCancel,
        // Soldier (GDD 5.1, 8.3). Ditambah di akhir agar nilai ID lama di SoundLibrary tidak bergeser.
        SoldierAim,
        SoldierFire,
        SoldierHit,
        SoldierDeath,
        SoldierRadio,
        DoorOpen,
        // Granat (GDD 8.3: lempar granat, ledakan granat).
        GrenadeThrow,
        GrenadeExplode,
    }
}
