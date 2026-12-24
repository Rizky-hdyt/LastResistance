using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Inventory;
using LastResistance.Player;
using LastResistance.UI;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Storage 6 slot dan Inventory (GDD A.4, A.5, 4.3, 6.6):
// - aksi Gameplay/Inventory (Tab) dan Gameplay/DropItem (G) (GDD 6.1)
// - ikon item 32 px yang belum ada (amunisi shotgun, granat besar) dan bingkai pilihan slot
// - ItemData (amunisi pistol/rifle/shotgun 60, medkit 3, granat 5) + ItemCatalog di Data/Items
// - prefab ItemPickup (item tergeletak / dibuang, [E])
// - Rex: PlayerStorage, dan storage dihubungkan ke PlayerWeapons, PlayerMedkit, PlayerGrenade
// - Level 1: panel Inventory (loadout 3, storage 2 × 3, key item 4, info) dan HUD kanan bawah granat + medkit
// DIGANTIKAN 23 Desember 2026: tampilan layar ini sekarang ditata AgentScripts/RapikanUI.cs. Skrip ini menimpa tampilan baru;
// bila terpaksa dijalankan, jalankan RapikanUI "semua" sesudahnya.
public static class BuildInventory
{
    const string Root = "Assets/_Project";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";
    const string PlayerPrefab = Root + "/Prefabs/Player_Rex.prefab";
    const string InputPath = Root + "/Settings/LastResistanceControls.inputactions";
    const string Items = Root + "/Data/Items/";
    const string IconsOut = Root + "/Art/UI/Icons/";
    const string Proto = Root + "/Art/UI/Prototype/";
    const string Hud = Root + "/Art/UI/Skin/Hud/";

    static T L<T>(string p) where T : Object => AssetDatabase.LoadAssetAtPath<T>(p);
    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);

    static void SetRefs(Object target, params (string prop, Object value)[] refs)
    {
        var so = new SerializedObject(target);
        foreach (var (prop, value) in refs)
        {
            var p = so.FindProperty(prop);
            if (p == null) throw new System.Exception($"{target.GetType().Name}.{prop} tidak ada");
            p.objectReferenceValue = value;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------- 1. Input ----------
    static string AddActions()
    {
        var asset = Object.Instantiate(L<InputActionAsset>(InputPath));
        var map = asset.FindActionMap("Gameplay", true);
        var added = new List<string>();
        foreach (var (name, key) in new[] { ("Inventory", "<Keyboard>/tab"), ("DropItem", "<Keyboard>/g") })
        {
            if (map.FindAction(name) != null) continue;
            map.AddAction(name, InputActionType.Button).AddBinding(key, groups: "Keyboard&Mouse");
            added.Add(name);
        }
        if (added.Count > 0)
        {
            File.WriteAllText(InputPath, asset.ToJson());
            AssetDatabase.ImportAsset(InputPath, ImportAssetOptions.ForceUpdate);
        }
        Object.DestroyImmediate(asset);
        return added.Count > 0 ? "Input: ditambah " + string.Join(", ", added) : "Input: Inventory dan DropItem sudah ada";
    }

    // ---------- 2. Ikon ----------
    static readonly List<(string path, Vector4 border)> Written = new List<(string, Vector4)>();

    static void SavePng(Color32[] topDown, int w, int h, string name, Vector4 border)
    {
        var raw = new Color32[w * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) raw[(h - 1 - y) * w + x] = topDown[y * w + x];
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.SetPixels32(raw);
        File.WriteAllBytes(IconsOut + name + ".png", tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        Written.Add((IconsOut + name + ".png", border));
    }

    static Color32[] FromRows(string[] rows, Dictionary<char, Color32> pal, out int w, out int h)
    {
        h = rows.Length; w = rows[0].Length;
        var px = new Color32[w * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            px[y * w + x] = pal.TryGetValue(rows[y][x], out var c) ? c : new Color32(0, 0, 0, 0);
        return px;
    }

    static void Icons()
    {
        Directory.CreateDirectory(IconsOut);
        Written.Clear();

        // Amunisi shotgun: dua selongsong merah dengan pangkal kuningan, 14 × 28.
        string[] shell =
        {
            "..####..####..", ".#rrrr##rrrr#.", ".#Rrrr##Rrrr#.", ".#Rrrr##Rrrr#.", ".#Rrdr##Rrdr#.", ".#Rrrr##Rrrr#.",
            ".#Rrrr##Rrrr#.", ".#Rrdr##Rrdr#.", ".#Rrrr##Rrrr#.", ".#Rrrr##Rrrr#.", ".#Rrdr##Rrdr#.", ".#Rrrr##Rrrr#.",
            ".#Rrrr##Rrrr#.", ".#Rrdr##Rrdr#.", ".#Rrrr##Rrrr#.", ".#Rrrr##Rrrr#.", ".#Rrrr##Rrrr#.", ".#dddd##dddd#.",
            ".#Yyyy##Yyyy#.", ".#Yyyy##Yyyy#.", ".#Yyyb##Yyyb#.", ".#Yyyb##Yyyb#.", ".#Yyyb##Yyyb#.", "#YYyyb#YYyyb#.",
            "#yyyyb#yyyyb#.", "#bbbbb#bbbbb#.", ".#####.#####..", "..............",
        };
        var shellPal = new Dictionary<char, Color32>
        {
            ['#'] = C(28, 14, 16), ['r'] = C(176, 40, 36), ['R'] = C(226, 84, 66), ['d'] = C(112, 22, 24),
            ['Y'] = C(255, 226, 140), ['y'] = C(214, 164, 62), ['b'] = C(140, 96, 34),
        };
        SavePng(FromRows(shell, shellPal, out int sw, out int sh), sw, sh, "Icon_Ammo_Shotgun", Vector4.zero);

        // Granat untuk slot inventory: ikon HUD 8 × 9 diperbesar 2× (nearest) agar sebanding ikon 32 px lain.
        var g = new Texture2D(2, 2); g.LoadImage(File.ReadAllBytes(Proto + "Icon_Grenade.png"));
        int gw = g.width * 2, gh = g.height * 2;
        var gpx = new Color32[gw * gh];
        for (int y = 0; y < gh; y++) for (int x = 0; x < gw; x++) gpx[y * gw + x] = g.GetPixel(x / 2, g.height - 1 - y / 2);
        Object.DestroyImmediate(g);
        SavePng(gpx, gw, gh, "Icon_Grenade_Item", Vector4.zero);

        // Bingkai slot terpilih 20 × 20 (9-slice 3): garis oranye terang 2 px.
        var sel = new Color32[20 * 20];
        var o1 = C(255, 176, 64); var o2 = C(255, 226, 150);
        for (int y = 0; y < 20; y++) for (int x = 0; x < 20; x++)
        {
            bool outer = x == 0 || y == 0 || x == 19 || y == 19, inner = x == 1 || y == 1 || x == 18 || y == 18;
            if (outer) sel[y * 20 + x] = o1; else if (inner) sel[y * 20 + x] = o2;
        }
        SavePng(sel, 20, 20, "Inv_Select", new Vector4(3, 3, 3, 3));

        // Latar panel Inventory 16 × 16 (9-slice 4): isi gelap padat (tidak tembus pandang, tanpa tekstur), garis
        // oranye tipis di atas, bevel terang/gelap. Revisi 29 Nov 2026: latar tidak buram.
        var bg = new Color32[16 * 16];
        var outline = C(11, 9, 16); var fill = C(26, 23, 34); var hi = C(62, 56, 76); var lo = C(15, 13, 21); var orange = C(232, 134, 42);
        for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++)
        {
            Color32 c = fill;
            if (x == 0 || x == 15 || y == 0 || y == 15) c = outline;
            else if (y == 1) c = orange;
            else if (y == 2 || x == 1) c = hi;
            else if (y == 14 || x == 14) c = lo;
            bg[y * 16 + x] = c;
        }
        bg[0] = bg[15] = bg[15 * 16] = bg[15 * 16 + 15] = new Color32(0, 0, 0, 0); // sudut membulat 1 px
        SavePng(bg, 16, 16, "Inv_Panel", new Vector4(4, 4, 4, 4));

        AssetDatabase.Refresh();
        foreach (var (p, border) in Written)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point; ti.mipmapEnabled = false;
            ti.textureCompression = TextureImporterCompression.Uncompressed; ti.wrapMode = TextureWrapMode.Clamp;
            var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect; s.spriteBorder = border; s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            ti.SetTextureSettings(s); ti.SaveAndReimport();
        }
    }

    // ---------- 3. Data item ----------
    static ItemData Item(string file, string name, ItemKind kind, AmmoType ammo, Sprite icon, Sprite world, int maxStack)
    {
        string path = Items + file + ".asset";
        var d = L<ItemData>(path);
        if (d == null) { d = ScriptableObject.CreateInstance<ItemData>(); AssetDatabase.CreateAsset(d, path); }
        d.itemName = name; d.kind = kind; d.ammoType = ammo; d.icon = icon; d.worldSprite = world; d.maxStack = maxStack;
        EditorUtility.SetDirty(d);
        return d;
    }

    // ---------- UI ----------
    static Font font;

    static RectTransform R(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform; rt.anchorMin = rt.anchorMax = anchor; rt.pivot = pivot; rt.anchoredPosition = pos; rt.sizeDelta = size;
        return rt;
    }

    static Image I(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Sprite sprite, bool sliced = false, bool raycast = false)
    {
        var img = R(name, parent, anchor, anchor, pos, size).gameObject.AddComponent<Image>();
        img.sprite = sprite; img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        img.pixelsPerUnitMultiplier = 100f / 32f; // 1 px sprite = 1 px game (lihat BuildMenus)
        img.raycastTarget = raycast;
        return img;
    }

    static Text T(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, string text, TextAnchor align, Color color, bool wrap = false)
    {
        var t = R(name, parent, anchor, anchor, pos, size).gameObject.AddComponent<Text>();
        t.font = font; t.fontSize = font.fontSize; t.text = text; t.alignment = align; t.color = color;
        t.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        t.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(1, -1);
        return t;
    }

    static readonly Color TextCol = new Color(0.93f, 0.89f, 0.8f), Dim = new Color(0.62f, 0.58f, 0.52f), Accent = new Color(1f, 0.72f, 0.3f);

    static InventorySlotView Slot(string name, Transform parent, Vector2 pos, float size, Sprite slotSprite, Sprite selSprite)
    {
        var bg = I(name, parent, new Vector2(0, 1), pos, new Vector2(size, size), slotSprite, true, true);
        bg.rectTransform.pivot = new Vector2(0, 1); bg.rectTransform.anchoredPosition = pos;
        var icon = I("Ikon", bg.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(16, 16), null);
        icon.preserveAspect = true;
        var count = T("Jumlah", bg.transform, new Vector2(1, 0), new Vector2(-3, 2), new Vector2(30, 9), "", TextAnchor.LowerRight, TextCol);
        count.rectTransform.pivot = new Vector2(1, 0); count.rectTransform.anchoredPosition = new Vector2(-3, 2);
        var sel = I("Pilih", bg.transform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, selSprite, true);
        sel.rectTransform.anchorMin = Vector2.zero; sel.rectTransform.anchorMax = Vector2.one; sel.rectTransform.sizeDelta = Vector2.zero;
        sel.enabled = false;
        var view = bg.gameObject.AddComponent<InventorySlotView>();
        SetRefs(view, ("icon", icon), ("count", count), ("selection", sel));
        return view;
    }

    static string BuildPanel(PlayerWeapons weapons, PlayerStorage storage)
    {
        var ui = GameObject.Find("UI").transform;
        var old = ui.Find("Inventory"); if (old != null) Object.DestroyImmediate(old.gameObject);

        // Akar selayar (tidak menangkap klik) agar ikon seret bisa bergerak di mana saja.
        var rootRt = R("Inventory", ui, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        rootRt.anchorMin = Vector2.zero; rootRt.anchorMax = Vector2.one; rootRt.sizeDelta = Vector2.zero;
        rootRt.SetSiblingIndex(ui.Find("HUD").GetSiblingIndex() + 1); // di atas HUD, di bawah Game Over/Pause

        var slotSprite = L<Sprite>(Hud + "Hud_Slot.png");
        var selSprite = L<Sprite>(IconsOut + "Inv_Select.png");
        // Panel melebar (revisi 29 Nov 2026): tiga kolom berdampingan (senjata | storage 2 × 3 | key item), teks info di
        // bawah. Latar padat tanpa tekstur agar tidak terlihat buram. Menutupi sebagian layar (GDD 6.6).
        const float S = 36, Gap = 6, K = 24, KGap = 4, X0 = 16, ColGap = 20, Top = -40;
        float colW = 3 * S + 2 * Gap;                       // 120
        float xs = X0 + colW + ColGap, xk = xs + colW + ColGap;
        float W = xk + 2 * K + KGap + 12, H = 156;
        var panel = I("Panel", rootRt, new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(W, H), L<Sprite>(IconsOut + "Inv_Panel.png"), true, true);
        var p = panel.transform;
        Vector2 TL = new Vector2(0, 1);

        T("Judul", p, new Vector2(0.5f, 1), new Vector2(0, -8), new Vector2(W, 10), "INVENTORY", TextAnchor.UpperCenter, Accent);

        T("H_Senjata", p, TL, new Vector2(X0, -26), new Vector2(colW, 9), "SENJATA", TextAnchor.UpperCenter, Dim);
        var melee = Slot("Melee", p, new Vector2(X0, Top), S, slotSprite, selSprite);
        var r1 = Slot("Ranged1", p, new Vector2(X0 + S + Gap, Top), S, slotSprite, selSprite);
        var r2 = Slot("Ranged2", p, new Vector2(X0 + 2 * (S + Gap), Top), S, slotSprite, selSprite);

        T("H_Storage", p, TL, new Vector2(xs, -26), new Vector2(colW, 9), "STORAGE", TextAnchor.UpperCenter, Dim);
        var storageViews = new InventorySlotView[6];
        for (int i = 0; i < 6; i++)
        {
            int row = i / 3, col = i % 3;
            storageViews[i] = Slot($"Storage{i + 1}", p, new Vector2(xs + col * (S + Gap), Top - row * (S + Gap)), S, slotSprite, selSprite);
        }

        T("H_Key", p, TL, new Vector2(xk - 4, -26), new Vector2(2 * K + KGap + 8, 9), "KEY", TextAnchor.UpperCenter, Dim);
        var keyViews = new InventorySlotView[4];
        for (int i = 0; i < 4; i++) keyViews[i] = Slot($"Key{i + 1}", p, new Vector2(xk + (i % 2) * (K + KGap), Top - (i / 2) * (K + KGap)), K, slotSprite, selSprite);

        var info = T("Info", p, new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(W - 24, 22), "", TextAnchor.LowerCenter, TextCol, true);
        info.rectTransform.pivot = new Vector2(0.5f, 0);

        var drag = I("IkonSeret", rootRt, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(16, 16), null);
        drag.color = new Color(1f, 1f, 1f, 0.85f);
        drag.enabled = false;

        var inv = rootRt.gameObject.AddComponent<InventoryPanel>();
        var so = new SerializedObject(inv);
        so.FindProperty("weapons").objectReferenceValue = weapons;
        so.FindProperty("storage").objectReferenceValue = storage;
        so.FindProperty("panel").objectReferenceValue = panel.gameObject;
        so.FindProperty("panelArea").objectReferenceValue = panel.rectTransform;
        so.FindProperty("meleeSlot").objectReferenceValue = melee;
        void Arr(string prop, InventorySlotView[] v)
        {
            var a = so.FindProperty(prop); a.arraySize = v.Length;
            for (int i = 0; i < v.Length; i++) a.GetArrayElementAtIndex(i).objectReferenceValue = v[i];
        }
        Arr("rangedSlots", new[] { r1, r2 });
        Arr("storageSlots", storageViews);
        Arr("keySlots", keyViews);
        so.FindProperty("infoText").objectReferenceValue = info;
        so.FindProperty("dragIcon").objectReferenceValue = drag;
        so.ApplyModifiedPropertiesWithoutUndo();
        panel.gameObject.SetActive(false);
        return $"Panel Inventory: {W}×{H}, loadout 3, storage 6 (2×3), key item 4";
    }

    static string BuildHudCorner(PlayerGrenade grenades, PlayerMedkit medkits)
    {
        var hudT = GameObject.Find("UI").transform.Find("HUD");
        var old = hudT.Find("KananBawah"); if (old != null) Object.DestroyImmediate(old.gameObject);
        var plate = I("KananBawah", hudT, new Vector2(1, 0), new Vector2(-6, 6), new Vector2(78, 19), L<Sprite>(Hud + "Hud_Plate.png"), true);
        plate.rectTransform.pivot = new Vector2(1, 0); plate.rectTransform.anchoredPosition = new Vector2(-6, 6);
        var mid = new Vector2(0, 0.5f);
        var gi = I("IkonGranat", plate.transform, mid, new Vector2(6, 0), new Vector2(8, 9), L<Sprite>(Proto + "Icon_Grenade.png")); gi.rectTransform.pivot = mid;
        var gt = T("JumlahGranat", plate.transform, mid, new Vector2(17, 0), new Vector2(20, 9), "x0", TextAnchor.MiddleLeft, TextCol); gt.rectTransform.pivot = mid;
        var mi = I("IkonMedkit", plate.transform, mid, new Vector2(42, 0), new Vector2(9, 9), L<Sprite>(Proto + "Icon_MedkitCross.png")); mi.rectTransform.pivot = mid;
        var mt = T("JumlahMedkit", plate.transform, mid, new Vector2(54, 0), new Vector2(20, 9), "x0", TextAnchor.MiddleLeft, TextCol); mt.rectTransform.pivot = mid;
        SetRefs(hudT.GetComponent<HUD>(), ("grenades", grenades), ("grenadeText", gt), ("medkits", medkits), ("medkitText", mt));
        return "HUD kanan bawah: granat + medkit (jumlah dari storage)";
    }

    public static string Run()
    {
        var log = new StringBuilder();
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        log.AppendLine(AddActions());

        Icons();
        log.AppendLine("Ikon: " + string.Join(", ", Written.Select(w => Path.GetFileNameWithoutExtension(w.path))));

        if (!AssetDatabase.IsValidFolder(Items.TrimEnd('/'))) AssetDatabase.CreateFolder(Root + "/Data", "Items");
        var items = new[]
        {
            Item("Item_Ammo_Pistol", "Amunisi pistol", ItemKind.Ammo, AmmoType.Pistol, L<Sprite>(Proto + "Icon_Bullet.png"), null, 60),
            Item("Item_Ammo_Rifle", "Amunisi rifle", ItemKind.Ammo, AmmoType.Rifle, L<Sprite>(Proto + "Icon_Magazine.png"), null, 60),
            Item("Item_Ammo_Shotgun", "Amunisi shotgun", ItemKind.Ammo, AmmoType.Shotgun, L<Sprite>(IconsOut + "Icon_Ammo_Shotgun.png"), null, 60),
            Item("Item_Medkit", "Medkit", ItemKind.Medkit, AmmoType.Pistol, L<Sprite>(Proto + "Icon_Medkit.png"), null, 3),
            Item("Item_Grenade", "Granat", ItemKind.Grenade, AmmoType.Pistol, L<Sprite>(IconsOut + "Icon_Grenade_Item.png"), L<Sprite>(Root + "/Art/Weapons/Prototype32/Grenade.png"), 5),
        };
        string catPath = Items + "ItemCatalog.asset";
        var catalog = L<ItemCatalog>(catPath);
        if (catalog == null) { catalog = ScriptableObject.CreateInstance<ItemCatalog>(); AssetDatabase.CreateAsset(catalog, catPath); }
        catalog.items = items;
        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssets();
        log.AppendLine("Data/Items: " + string.Join(", ", items.Select(i => $"{i.itemName} ({i.maxStack})")) + " + ItemCatalog");

        // Prefab pickup item.
        if (!AssetDatabase.IsValidFolder(Root + "/Prefabs/Items")) AssetDatabase.CreateFolder(Root + "/Prefabs", "Items");
        var wp = L<GameObject>(Root + "/Prefabs/Weapons/WeaponPickup.prefab");
        var pGo = new GameObject("ItemPickup");
        var pSr = pGo.AddComponent<SpriteRenderer>(); pSr.sortingOrder = 3;
        var pArea = pGo.AddComponent<BoxCollider2D>(); pArea.isTrigger = true; pArea.size = new Vector2(1.1f, 0.8f); pArea.offset = new Vector2(0f, 0.4f);
        var prompt = Object.Instantiate(wp.transform.Find("Prompt_E").gameObject, pGo.transform); prompt.name = "Prompt_E";
        var ip = pGo.AddComponent<ItemPickup>();
        SetRefs(ip, ("prompt", prompt), ("area", pArea), ("sprite", pSr));
        var pickupPrefab = PrefabUtility.SaveAsPrefabAsset(pGo, Root + "/Prefabs/Items/ItemPickup.prefab").GetComponent<ItemPickup>();
        Object.DestroyImmediate(pGo);
        log.AppendLine("Prefab: Items/ItemPickup ([E])");

        // Rex: PlayerStorage dan sambungan storage.
        var pr = PrefabUtility.LoadPrefabContents(PlayerPrefab);
        var st = pr.GetComponent<PlayerStorage>(); if (st == null) st = pr.AddComponent<PlayerStorage>();
        SetRefs(st, ("data", L<PlayerData>(Root + "/Data/PlayerData.asset")), ("catalog", catalog), ("pickupPrefab", pickupPrefab));
        SetRefs(pr.GetComponent<PlayerWeapons>(), ("storage", st));
        SetRefs(pr.GetComponent<PlayerMedkit>(), ("storage", st));
        SetRefs(pr.GetComponent<PlayerGrenade>(), ("storage", st));
        PrefabUtility.SaveAsPrefabAsset(pr, PlayerPrefab);
        PrefabUtility.UnloadPrefabContents(pr);
        log.AppendLine("Rex: PlayerStorage (6 slot) terhubung ke PlayerWeapons, PlayerMedkit, PlayerGrenade");

        // Scene: panel Inventory dan HUD.
        font = L<Font>(Root + "/Art/UI/Fonts/LR_Pixel.fontsettings");
        var weapons = Object.FindAnyObjectByType<PlayerWeapons>();
        var storage = weapons.GetComponent<PlayerStorage>();
        if (storage == null) throw new System.Exception("PlayerStorage belum ada di Rex scene (override prefab?)");
        log.AppendLine(BuildPanel(weapons, storage));
        log.AppendLine(BuildHudCorner(weapons.GetComponent<PlayerGrenade>(), weapons.GetComponent<PlayerMedkit>()));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        return log.ToString();
    }
}
