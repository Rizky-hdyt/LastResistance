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
        // The Mutated Brute (GDD 5.2 tanda serangan terdengar, 8.3).
        BruteRoar,
        BruteGrowl,
        BruteStomp,
        BruteSlam,
        BruteCrash,
        BruteHit,
        BruteDeath,
        BruteGrab,
        BruteStep,
        // Langkah lari pemain (ditambah di akhir agar indeks SoundLibrary lama tidak bergeser).
        PlayerStep,
        // Jingle layar Area Result (GDD 8.2).
        AreaClear,
        // Senjata pemain (GDD 8.3): tembakan, reload tiga tahap, dan reload batal. Erangan Mutant terpisah dari bunyi peluru
        // mengenai tubuhnya (MutantHit), jadi bisa dibatasi agar tidak berbunyi di setiap peluru.
        RifleFire,
        PistolFire,
        ShotgunFire,
        ReloadStart,
        ReloadInsert,
        ReloadDone,
        ReloadCancel,
        MutantPain,
    }
}
