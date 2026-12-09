namespace LastResistance.Combat
{
    /// <summary>
    /// Musuh biasa yang bisa didorong dan dihentikan sesaat oleh Amunisi Kejut (GDD 4.1). Boss tidak mengimplementasikan
    /// ini (GDD 5.2: boss tidak terdorong). Musuh yang terdorong ke lubang langsung kalah lewat PitZone.
    /// </summary>
    public interface IKnockback
    {
        /// <summary>Dorong sejauh <paramref name="distance"/> tile ke arah <paramref name="directionX"/> (−1/1) dan hentikan
        /// serangan selama <paramref name="stunTime"/> detik. Dorongan berlangsung <paramref name="pushDuration"/> detik.
        /// Diabaikan jika musuh masih berhenti dari dorongan sebelumnya.</summary>
        void Knockback(float directionX, float distance, float stunTime, float pushDuration);
    }
}
