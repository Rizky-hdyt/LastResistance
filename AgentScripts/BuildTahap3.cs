using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Enemies;
using LastResistance.Interaction;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tahap 3 revisi GDD 9 Desember 2026 (puzzle menggantikan boss area, GDD 5.3, 5.4, 9.3). Tata letak usulan:
// - S1: peti pistol diganti tuas (x 44) yang membuka barikade jalan (x 46,5) → mengajarkan E.
// - S5b: zona penyelamatan NPC. Penyintas Raider_3 di atap mobil x 253, dikepung 4 Zombie Man (CP4 dan CP5 mengapitnya).
// - S6: The Mutated Brute dan arena dihapus. Peti persediaan dekat pintu keluar (x 300), gerbang keluar dikunci
//   (KeyGate) dan dibuka dengan kunci dari NPC; melewatinya → timer berhenti + Area Result (AreaExit).
// - Aset Brute dihapus; aset Mutant lama dihapus jika tidak dipakai scene atau prefab lain.
public static class BuildTahap3
{
    const string Root = "Assets/_Project";
    const string Scene = Root + "/Scenes/Level1_RuinedCity.unity";
    const string Raider3 = Root + "/Art/Characters/Raider/Raider_3/";

    // ---------- Gambar piksel kecil ----------
    static Sprite SavePng(string path, int w, int h, System.Func<int, int, Color32> px, Vector2 pivot)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) tex.SetPixel(x, y, px(x, y));
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false;
        var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
        s.spriteAlignment = (int)SpriteAlignment.Custom; s.spritePivot = pivot;
        ti.SetTextureSettings(s); ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static readonly Color32 Clear = new Color32(0, 0, 0, 0), Dark = new Color32(28, 24, 30, 255),
        Brass = new Color32(214, 168, 72, 255), BrassHi = new Color32(246, 214, 120, 255), Steel = new Color32(110, 116, 128, 255),
        SteelHi = new Color32(160, 166, 178, 255), Red = new Color32(196, 46, 38, 255), RedHi = new Color32(236, 90, 70, 255);

    // Ikon kunci 32×32 (GDD 7.2: ikon item 32×32): kepala bulat berlubang + batang + 2 gigi, kuningan berbingkai gelap.
    static Color32 KeyIcon(int x, int y)
    {
        float dx = x - 10.5f, dy = y - 16f, r = Mathf.Sqrt(dx * dx + dy * dy);
        bool head = r <= 6.5f && r >= 2.6f;
        bool shaft = x >= 15 && x <= 27 && y >= 15 && y <= 17;
        bool teeth = (x >= 22 && x <= 23 && y >= 11 && y <= 14) || (x >= 26 && x <= 27 && y >= 12 && y <= 14);
        bool inside = head || shaft || teeth;
        bool edge = !inside && Neighbor(x, y, (a, b) => { float ex = a - 10.5f, ey = b - 16f, er = Mathf.Sqrt(ex * ex + ey * ey);
            return (er <= 6.5f && er >= 2.6f) || (a >= 15 && a <= 27 && b >= 15 && b <= 17) || (a >= 22 && a <= 23 && b >= 11 && b <= 14) || (a >= 26 && a <= 27 && b >= 12 && b <= 14); });
        if (edge) return Dark;
        if (!inside) return Clear;
        return (y >= 17 && head) || y == 17 ? BrassHi : Brass;
    }

    static bool Neighbor(int x, int y, System.Func<int, int, bool> f) => f(x + 1, y) || f(x - 1, y) || f(x, y + 1) || f(x, y - 1);

    // Tuas 16×24: alas baja + gagang merah miring ke kiri (off) atau ke kanan (on). Pivot di bawah tengah.
    static Color32 LeverPx(int x, int y, bool on)
    {
        bool baseBox = y <= 4 && x >= 2 && x <= 13;
        if (baseBox) return (y == 0 || y == 4 || x == 2 || x == 13) ? Dark : (y == 3 ? SteelHi : Steel);
        // Gagang: garis dari (8,5) ke (on ? 13 : 3, 19), tebal 2, bola merah di ujung.
        float tx = on ? 13f : 3f, ty = 19f;
        float t = Mathf.Clamp01((y - 5f) / (ty - 5f));
        float cx = Mathf.Lerp(8f, tx, t);
        bool stick = y >= 5 && y <= 19 && Mathf.Abs(x - cx) <= 1f;
        float bx = x - tx, by = y - 20.5f;
        bool knob = bx * bx + by * by <= 6.5f;
        if (knob) return (bx * bx + by * by <= 2f && by > 0) ? RedHi : Red;
        if (stick) return Mathf.Abs(x - cx) <= 0.5f ? SteelHi : Steel;
        return Clear;
    }

    static Sprite FrameOf(string sheet, int i) =>
        AssetDatabase.LoadAllAssetsAtPath(Raider3 + sheet + ".png").OfType<Sprite>().First(s => s.name == $"Raider_3_{sheet}_{i}");

    static AnimatorController NpcController()
    {
        string dir = Root + "/Animations/NPC";
        if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder(Root + "/Animations", "NPC");
        string ctrlPath = dir + "/NPC_Survivor.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        var sm = ctrl.layers[0].stateMachine;
        // Idle setelah selamat, Alert (Idle_2, waspada) saat terjebak, Defend (ayunan bat Attack_1) sesekali.
        foreach (var (state, sheet, n, fps, loop) in new[] { ("Idle", "Idle", 6, 6f, true), ("Alert", "Idle_2", 5, 8f, true), ("Defend", "Attack_1", 5, 12f, false) })
        {
            string cp = $"{dir}/NPC_Survivor_{state}.anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(cp);
            if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, cp); }
            clip.frameRate = fps;
            var keys = new ObjectReferenceKeyframe[n + 1];
            for (int i = 0; i <= n; i++) keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = FrameOf(sheet, Mathf.Min(i, n - 1)) };
            clip.ClearCurves();
            AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
            var st = AnimationUtility.GetAnimationClipSettings(clip); st.loopTime = loop; AnimationUtility.SetAnimationClipSettings(clip, st);
            EditorUtility.SetDirty(clip);
            var s = sm.AddState(state); s.motion = clip;
            if (state == "Idle") sm.defaultState = s;
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(ctrlPath, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrlPath);
    }

    static void Set(Object target, params (string prop, object value)[] values)
    {
        var so = new SerializedObject(target);
        foreach (var (prop, value) in values)
        {
            var p = so.FindProperty(prop);
            if (p == null) throw new System.Exception($"Properti {prop} tidak ada di {target.GetType().Name}");
            switch (value)
            {
                case Object o: p.objectReferenceValue = o; break;
                case bool b: p.boolValue = b; break;
                case Object[] arr:
                    p.arraySize = arr.Length;
                    for (int i = 0; i < arr.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = arr[i];
                    break;
                case null: p.objectReferenceValue = null; break;
            }
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static GameObject ClonePrompt(GameObject template, Transform parent, Vector3 localPos)
    {
        var p = Object.Instantiate(template, parent);
        p.name = "Prompt_E";
        p.transform.localPosition = localPos;
        p.SetActive(false);
        return p;
    }

    static Transform Find(IEnumerable<Transform> all, string name) => all.First(t => t != null && t.name == name);

    public static string Run()
    {
        var log = new StringBuilder();

        // ---------- Aset baru ----------
        var keyIcon = SavePng(Root + "/Art/UI/Prototype/Icon_KeyGate.png", 32, 32, KeyIcon, new Vector2(0.5f, 0.5f));
        var leverOff = SavePng(Root + "/Art/Objects/Prototype32/Lever_Off.png", 16, 24, (x, y) => LeverPx(x, y, false), new Vector2(0.5f, 0f));
        var leverOn = SavePng(Root + "/Art/Objects/Prototype32/Lever_On.png", 16, 24, (x, y) => LeverPx(x, y, true), new Vector2(0.5f, 0f));
        string keyPath = Root + "/Data/Items/Item_Key_GerbangKota.asset";
        var key = AssetDatabase.LoadAssetAtPath<ItemData>(keyPath);
        if (key == null) { key = ScriptableObject.CreateInstance<ItemData>(); AssetDatabase.CreateAsset(key, keyPath); }
        key.itemName = "Kunci gerbang kota"; key.kind = ItemKind.Key; key.icon = keyIcon; key.maxStack = 1;
        EditorUtility.SetDirty(key);
        var npcCtrl = NpcController();
        log.AppendLine("Aset: ikon kunci, tuas off/on, Item_Key_GerbangKota, NPC_Survivor.controller");

        // ---------- Scene ----------
        var scene = EditorSceneManager.OpenScene(Scene, OpenSceneMode.Single);
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        var level = Find(all, "Level");
        Transform Group(string prefix) => level.Cast<Transform>().First(t => t.name.StartsWith(prefix));
        var s1 = Group("S1"); var s5b = Group("S5b"); var s6 = Group("S6");
        var promptTemplate = Find(all, "PetiPersediaan").Find("Prompt_E").gameObject;
        int enemyLayer = LayerMask.NameToLayer("Default");

        // S1: barikade (bekas barikade pintu arena) + tuas.
        var barricade = Find(all, "Gerbang_Masuk");
        barricade.name = "Barikade_S1";
        barricade.SetParent(s1, true);
        barricade.position = new Vector3(46.5f, barricade.position.y, barricade.position.z);
        Set(barricade.GetComponent<ArenaGate>(), ("startClosed", true));
        var lever = new GameObject("Tuas_S1");
        lever.transform.SetParent(s1, false);
        lever.transform.position = new Vector3(44f, 0f, 0f);
        var lsr = lever.AddComponent<SpriteRenderer>(); lsr.sprite = leverOff; lsr.sortingOrder = 5;
        var lbox = lever.AddComponent<BoxCollider2D>(); lbox.isTrigger = true; lbox.size = new Vector2(1f, 1.2f); lbox.offset = new Vector2(0f, 0.6f);
        var lprompt = ClonePrompt(promptTemplate, lever.transform, new Vector3(0f, 1.6f, 0f));
        var lv = lever.AddComponent<Lever>();
        Set(lv, ("prompt", lprompt), ("area", lbox), ("gate", barricade.GetComponent<ArenaGate>()), ("sprite", lsr), ("offSprite", leverOff), ("onSprite", leverOn));
        log.AppendLine("S1: Barikade_S1 x 46,5 (tertutup) + Tuas_S1 x 44");

        // S5b: NPC penyintas di atap mobil x 253, dijaga 4 Zombie Man.
        s5b.name = "S5b_PenyelamatanNPC";
        var car = Find(all, "Mobil_S5b");
        float roof = car.GetComponent<SpriteRenderer>().bounds.max.y;
        var npc = new GameObject("NPC_Penyintas");
        npc.transform.SetParent(s5b, false);
        npc.transform.position = new Vector3(car.position.x, roof, 0f);
        var nvis = new GameObject("Visual"); nvis.transform.SetParent(npc.transform, false);
        var nsr = nvis.AddComponent<SpriteRenderer>(); nsr.sprite = FrameOf("Idle", 0); nsr.sortingOrder = 9;
        nsr.color = new Color(0.78f, 0.9f, 1f); // warna baju beda per level (GDD 5.4): Ruined City kebiruan (usulan)
        var nanim = nvis.AddComponent<Animator>(); nanim.runtimeAnimatorController = npcCtrl;
        // Area interaksi menutup NPC dan mobil, jadi pemain bisa bicara dari tanah di samping mobil.
        var nbox = npc.AddComponent<BoxCollider2D>(); nbox.isTrigger = true; nbox.size = new Vector2(3.6f, 2.6f); nbox.offset = new Vector2(0f, 1.3f - roof);
        var nprompt = ClonePrompt(promptTemplate, npc.transform, new Vector3(0f, 2.6f, 0f));
        var guards = all.Where(t => t.parent == s5b && t.GetComponent<Zombie>() != null).Select(t => (Object)t.GetComponent<Zombie>()).ToArray();
        var ns = npc.AddComponent<NpcSurvivor>();
        Set(ns, ("prompt", nprompt), ("area", nbox), ("guards", guards), ("reward", key), ("visual", nvis.transform), ("animator", nanim));
        log.AppendLine($"S5b: NPC_Penyintas di ({npc.transform.position.x}, {roof:0.##}), penjaga {guards.Length} zombie");

        // S6: hapus Brute dan arena, peti persediaan dekat pintu keluar, gerbang keluar berkunci.
        s6.name = "S6_GerbangKeluar";
        foreach (var n in new[] { "MutatedBrute", "BossArena" })
        {
            var t = all.FirstOrDefault(x => x != null && x.name == n);
            if (t != null) { Object.DestroyImmediate(t.gameObject); log.AppendLine("Hapus " + n); }
        }
        var chest = Find(all, "PetiPersediaan");
        chest.position = new Vector3(300f, chest.position.y, chest.position.z);
        chest.gameObject.SetActive(true);
        var exitGate = Find(all, "Gerbang_Keluar").GetComponent<ArenaGate>();
        Set(exitGate, ("startClosed", true));
        var exit = Find(all, "PintuKeluar_Area1").GetComponent<AreaExit>();
        Set(exit, ("unlocked", false));
        var kg = new GameObject("GerbangKunci");
        kg.transform.SetParent(s6, false);
        kg.transform.position = new Vector3(303.4f, 0f, 0f);
        var kbox = kg.AddComponent<BoxCollider2D>(); kbox.isTrigger = true; kbox.size = new Vector2(1.2f, 2.4f); kbox.offset = new Vector2(0f, 1.2f);
        var kprompt = ClonePrompt(promptTemplate, kg.transform, new Vector3(0f, 2.8f, 0f));
        var gate = kg.AddComponent<KeyGate>();
        Set(gate, ("prompt", kprompt), ("area", kbox), ("key", key), ("gate", exitGate), ("exit", exit));
        log.AppendLine("S6: PetiPersediaan x 300, GerbangKunci x 303,4 (kunci gerbang kota) → PintuKeluar_Area1");

        // Bar HP boss tidak lagi punya boss di Ruined City.
        var bar = all.First(t => t != null && t.GetComponent<BossHealthBar>() != null).GetComponent<BossHealthBar>();
        Set(bar, ("boss", null));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // ---------- Hapus aset Brute; aset Mutant lama hanya jika tidak dipakai ----------
        foreach (var p in new[] { Root + "/Prefabs/Bosses", Root + "/Art/Bosses/MutatedBrute", Root + "/Data/Boss_MutatedBrute.asset" })
            log.AppendLine((AssetDatabase.DeleteAsset(p) ? "Dihapus: " : "Tidak ada: ") + p);
        var users = AssetDatabase.FindAssets("t:Scene t:Prefab t:AnimatorController", new[] { "Assets/_Project" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => !p.StartsWith(Root + "/Animations/Mutant") && !p.StartsWith(Root + "/Art/Enemies/Mutant"))
            .SelectMany(p => AssetDatabase.GetDependencies(p, true)).ToHashSet();
        foreach (var dir in new[] { Root + "/Animations/Mutant", Root + "/Art/Enemies/Mutant" })
        {
            var used = users.Where(u => u.StartsWith(dir + "/")).ToList();
            if (used.Count > 0) log.AppendLine($"Tidak dihapus (masih dipakai): {dir}: {string.Join(", ", used.Take(3))}");
            else log.AppendLine((AssetDatabase.DeleteAsset(dir) ? "Dihapus: " : "Gagal hapus: ") + dir);
        }
        AssetDatabase.SaveAssets();
        return log.ToString();
    }
}
