using LastResistance.Meta;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Satu baris pengubah tombol (GDD 6.8): klik, lalu tekan tombol baru. Esc membatalkan. Hasil disimpan ke GameSettings.
    /// </summary>
    public class RebindRow : MonoBehaviour
    {
        [Tooltip("Aksi, misalnya Gameplay/Jump")]
        [SerializeField] string actionPath;
        [Tooltip("Indeks binding di aksi (komposit Move: 1 = kiri, 2 = kanan; Fire/Melee: 0 = mouse, 1 = cadangan)")]
        [SerializeField] int bindingIndex;
        [SerializeField] Text bindingText;
        [SerializeField] Button button;

        InputActionRebindingExtensions.RebindingOperation operation;

        /// <summary>Sedang menunggu tombol baru (menu lain jangan bereaksi pada Esc).</summary>
        public static bool AnyRebinding { get; private set; }
        /// <summary>Frame saat rebinding terakhir selesai/batal (Esc yang membatalkan tidak boleh ikut menutup menu).</summary>
        public static int EndedFrame { get; private set; } = -1;

        void Awake() => button.onClick.AddListener(StartRebind);
        void OnEnable() => Refresh();

        void OnDisable()
        {
            if (operation != null) operation.Cancel();
        }

        public void Refresh()
        {
            var action = InputSystem.actions.FindAction(actionPath);
            if (action == null || bindingIndex >= action.bindings.Count) { bindingText.text = "-"; return; }
            bindingText.text = DisplayName(action.bindings[bindingIndex].effectivePath);
        }

        static string DisplayName(string path)
        {
            switch (path)
            {
                case "<Mouse>/leftButton": return "Klik kiri";
                case "<Mouse>/rightButton": return "Klik kanan";
                case "<Mouse>/middleButton": return "Klik tengah";
            }
            string s = InputControlPath.ToHumanReadableString(path, InputControlPath.HumanReadableStringOptions.OmitDevice);
            return s.Length <= 1 ? s.ToUpperInvariant() : s;
        }

        void StartRebind()
        {
            if (AnyRebinding) return;
            var action = InputSystem.actions.FindAction(actionPath, true);
            bool wasEnabled = action.enabled;
            action.Disable();
            AnyRebinding = true;
            bindingText.text = "Tekan tombol...";
            operation = action.PerformInteractiveRebinding(bindingIndex)
                .WithControlsExcluding("<Pointer>/position")
                .WithControlsExcluding("<Pointer>/delta")
                .WithControlsExcluding("<Mouse>/scroll")
                .WithCancelingThrough("<Keyboard>/escape")
                .OnMatchWaitForAnother(0.1f)
                .OnComplete(_ => Finish(action, wasEnabled, true))
                .OnCancel(_ => Finish(action, wasEnabled, false))
                .Start();
        }

        void Finish(InputAction action, bool wasEnabled, bool changed)
        {
            operation?.Dispose();
            operation = null;
            if (wasEnabled) action.Enable();
            AnyRebinding = false;
            EndedFrame = Time.frameCount;
            if (changed) GameSettings.SaveBindings();
            Refresh();
        }
    }
}
