namespace Game.Global.SettingsDialog;

public class KeyboardInputControlBinderUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public InputActionBinderData inputActionBinder; //Field offset: 0x10
		public KeyboardInputControlBinderUpdater <>4__this; //Field offset: 0x30

		public <>c__DisplayClass21_0() { }

		internal void <StartBinding>b__0() { }

		internal bool <StartBinding>b__1() { }

		internal void <StartBinding>b__2() { }

	}

	private const int _bindingState = 1; //Field offset: 0x0
	private const int _bindedState = 0; //Field offset: 0x0
	private readonly List<ControlBindingSlot> _needChangeSlots; //Field offset: 0x20
	private readonly StringBuilder _matchingActionNames; //Field offset: 0x28
	private KeyboardControlBindings _bindings; //Field offset: 0x30
	private ModalDialogModel _modalDialogModel; //Field offset: 0x38
	private GameSetting _gameSetting; //Field offset: 0x40
	private GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x48
	private ControlBinderKeys _controlBinderKeys; //Field offset: 0x50
	private UpdaterPool _updaterPool; //Field offset: 0x58
	private InputActionBinder _inputActionBinder; //Field offset: 0x60
	private InputAction _backAction; //Field offset: 0x68
	private InputControl _cancelRebindControl; //Field offset: 0x70
	private Text<String> _cancelRebindDescription; //Field offset: 0x78
	private Text<String> _matchingActionFoundDialogDescription; //Field offset: 0x80
	private InputActionBinderData _bindingParams; //Field offset: 0x88
	private ModalDialogData _openedDialogData; //Field offset: 0xA8
	private string _bindingOldOverrideValue; //Field offset: 0xB0

	public KeyboardInputControlBinderUpdater() { }

	private void CancelDialogAction() { }

	private void CancelOpenedDialog() { }

	private void ConfirmDialogAction() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public KeyboardInputControlBinderUpdater Init(KeyboardControlBindings bindings, ModalDialogModel modalDialogModel, InputsEnabledModel inputsEnabledModel, InputActions inputActions, GameSetting gameSetting, GlobalLocalizationKeys globalLocalizationKeys, UpdaterPool updaterPool) { }

	private void OnCompleteRebindingAction(bool complete) { }

	protected virtual void OnUpdate() { }

	private void OpenMatchingActionFoundDialog() { }

	private void StartBinding(InputActionBinderData inputActionBinder) { }

}

