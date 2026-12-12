using LastResistance.Bosses;
using UnityEngine;
// Play mode: periksa raycast langkah boss di posisi sekarang (arah kiri). Tidak mengubah apa pun.
public static class ProbeClimb
{
    public static string Run()
    {
        var boss = Object.FindAnyObjectByType<MutantZombieBoss>();
        var col = boss.GetComponent<BoxCollider2D>();
        LayerMask m = 1 << 6;
        Vector2 feet = boss.transform.position; int f = -1;
        float hw = col.bounds.extents.x;
        var wall = Physics2D.Raycast(feet + new Vector2(0f, 0.15f), new Vector2(f, 0f), hw + 0.3f, m);
        string s = $"feet {feet} hw {hw:0.00} bounds {col.bounds.min}..{col.bounds.max} vy {boss.GetComponent<Rigidbody2D>().linearVelocity}\n";
        s += $"wall: {(wall.collider ? wall.collider.name + " @" + wall.point + " eff " + wall.collider.usedByEffector : "-")}\n";
        if (wall.collider)
        {
            var down = Physics2D.Raycast(new Vector2(wall.point.x + f * 0.1f, feet.y + 1.6f), Vector2.down, 1.7f, m);
            s += $"down: {(down.collider ? down.collider.name + " @" + down.point + " dist " + down.distance : "-")}\n";
        }
        foreach (float y in new[] { 1.7f, 3f })
        {
            var h = Physics2D.Raycast(feet + new Vector2(0f, y), new Vector2(f, 0f), hw + 0.15f, m);
            s += $"block y{y}: {(h.collider ? h.collider.name + " @" + h.point : "-")}\n";
        }
        var under = Physics2D.Raycast(feet + new Vector2(0f, 0.2f), Vector2.down, 1f, m);
        s += $"di bawah kaki: {(under.collider ? under.collider.name + " @" + under.point : "-")}";
        return s;
    }
}
