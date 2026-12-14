using UnityEngine;

namespace LastResistance.Enemies
{
    /// <summary>
    /// Angka Dominion Soldier (Tabel Data 6, GDD 5.1). HP = HP dasar area (GDD C.4) × pengali. Satu aset per kelompok area:
    /// di Ruined City Soldier menembak lebih lambat, mulai Abandoned Factory lebih cepat. Semua nilai awal untuk playtest.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Soldier Data", fileName = "Enemy_Soldier")]
    public class SoldierData : ScriptableObject
    {
        [Header("HP (GDD 5.1)")]
        [Tooltip("Pengali HP terhadap HP dasar area. Soldier ×1")]
        [Min(0.1f)] public float hpMultiplier = 1f;

        [Header("Perilaku (Tabel Data 6)")]
        [Tooltip("Kecepatan patroli, tile/detik: 2")]
        [Min(0f)] public float patrolSpeed = 2f;
        [Tooltip("Mulai bereaksi saat pemain terlihat dalam jarak ini, tile: 12")]
        [Min(0f)] public float sightRange = 12f;
        [Tooltip("Kecepatan peluru lurus, tile/detik. Ruined City 6, mulai Abandoned Factory 9")]
        [Min(0.1f)] public float bulletSpeed = 6f;
        [Tooltip("Lama tanda (membidik) sebelum menembak, detik: 0,4")]
        [Min(0f)] public float telegraphTime = 0.4f;
        [Tooltip("Jeda antar tembakan, detik. Ruined City 2, mulai Abandoned Factory 1,2")]
        [Min(0.1f)] public float fireInterval = 2f;
        [Tooltip("Peluru per tembakan (rentetan). Revisi 13 Desember 2026, permintaan tim: 3 (usulan)")]
        [Min(1)] public int burstCount = 3;
        [Tooltip("Jeda antar peluru dalam rentetan, detik. Usulan 13 Desember 2026: 0,08 (hampir bersamaan)")]
        [Min(0.01f)] public float burstSpacing = 0.08f;

        [Header("Memanggil bantuan (GDD 5.1, Tabel Data 6)")]
        [Tooltip("Soldier terakhir di kelompoknya yang tidak dikalahkan dalam waktu ini memakai radio, detik: 3")]
        [Min(0f)] public float callDelay = 3f;
        [Tooltip("Lama memegang radio sebelum bantuan datang, detik: 1,5")]
        [Min(0f)] public float radioTime = 1.5f;
        [Tooltip("Jumlah Soldier bantuan: Ruined City 5, Abandoned Factory 6, Contaminated Zone dan The CORE Facility 7")]
        [Min(0)] public int reinforcementCount = 5;
        [Tooltip("Soldier bantuan di layar pada saat yang sama, paling banyak: 3")]
        [Min(1)] public int maxReinforcementsOnScreen = 3;

        [Header("USULAN (belum ada di Tabel Data)")]
        [Tooltip("Jangkauan peluru, tile. Usulan: 14 (sedikit lebih jauh dari jarak pandang 12)")]
        [Min(1f)] public float bulletRange = 14f;
        [Tooltip("Sudut bidik terbesar ke atas/bawah dari arah hadap, derajat. Revisi GDD 9 Des 2026: 0 (tembakan hanya horizontal)")]
        [Range(0f, 80f)] public float maxAimAngle = 35f;
        [Tooltip("Jarak patroli ke kiri dan kanan dari posisi awal, tile. 0 = berjaga di tempat sambil menoleh. Usulan: 2")]
        [Min(0f)] public float patrolDistance = 2f;
        [Tooltip("Berhenti sejenak di ujung patroli, detik. Usulan: 1")]
        [Min(0f)] public float patrolPause = 1f;
        [Tooltip("Tetap siaga setelah pemain hilang dari pandangan, detik. Usulan: 1,5")]
        [Min(0f)] public float loseSightDelay = 1.5f;
        [Tooltip("Jeda antar Soldier bantuan yang keluar dari pintu, detik. Usulan: 1,2")]
        [Min(0f)] public float reinforcementInterval = 1.2f;
        [Tooltip("Lama Soldier bantuan keluar dari kegelapan pintu (siluet gelap → terang), detik. Usulan: 0,6")]
        [Min(0.05f)] public float emergeFadeTime = 0.6f;
        [Tooltip("Pintu dipakai hanya jika berada sejauh ini di depan pemain (arah level ke kanan), tile. Usulan: 3")]
        [Min(0f)] public float doorMinAhead = 3f;
        [Tooltip("...dan tidak lebih jauh dari ini dari pemain (masih tampak di layar), tile. Usulan: 16")]
        [Min(1f)] public float doorMaxDistance = 16f;
        [Tooltip("Tanpa pintu bantuan: Soldier bantuan muncul sejauh ini di luar tepi kanan layar lalu berjalan masuk, tile. Usulan 14 Desember 2026: 1")]
        [Min(0f)] public float edgeSpawnOutside = 1f;
        [Tooltip("Lama kilasan warna saat terkena serangan, detik. Usulan: 0,1")]
        [Min(0f)] public float hitFlashTime = 0.1f;
        [Tooltip("Lama pose tersentak saat terkena (tidak membatalkan bidikan atau radio), detik. Usulan: 0,2")]
        [Min(0f)] public float hurtTime = 0.2f;
        [Tooltip("Lama pose hentakan setelah menembak, detik. Usulan: 0,15")]
        [Min(0f)] public float shootPoseTime = 0.15f;
        [Tooltip("Mayat Soldier memudar lalu hilang dari map setelah ini, detik: 2 (revisi 29 Nov 2026: semua Soldier, sebelumnya hanya Soldier bantuan)")]
        [Min(0f)] public float corpseTime = 2f;
        [Tooltip("Lama memudar di akhir corpseTime, detik. Usulan: 0,6")]
        [Min(0.01f)] public float corpseFadeTime = 0.6f;

        [Header("Soldier granat (GDD 5.1, Tabel Data 6). Tanda = telegraphTime (0,6), jeda = fireInterval (3)")]
        [Tooltip("Melempar granat melengkung, tidak menembak")]
        public bool throwsGrenades;
        [Tooltip("Damage ledakan = pengali × damage sentuhan area: 1,5")]
        [Min(0f)] public float grenadeDamageMultiplier = 1.5f;
        [Tooltip("Radius ledakan, tile: 2")]
        [Min(0f)] public float grenadeRadius = 2f;
        [Tooltip("Jarak lempar terjauh, tile: 8")]
        [Min(0.5f)] public float grenadeMaxRange = 8f;
        [Tooltip("Lama terbang dekat dan jauh, detik: 0,4 dan 0,9")]
        public Vector2 grenadeFlightTime = new Vector2(0.4f, 0.9f);
        [Tooltip("Gravitasi granat, tile/detik²: 30")]
        [Min(1f)] public float grenadeGravity = 30f;

        [Header("Drop item (GDD 4.3, Tabel Data 5). Soldier bantuan tidak menjatuhkan item")]
        [Tooltip("Peluang menjatuhkan 1 item, 30%. Soldier tidak menjatuhkan senjata maupun kit upgrade (revisi GDD 9 Des 2026)")]
        [Range(0f, 1f)] public float dropItemChance = 0.3f;
        [Tooltip("Pembagian item (amunisi 60%, medkit 20%, granat 20%) dan jumlahnya sama dengan peti biasa")]
        public LastResistance.Level.ChestLootData dropLoot;
    }
}
