namespace Game.Global.SettingsDialog;

public class NullifyKeyBindingsInputUpdater : UpdaterPoolItem, IUpdater
{
	private List<InputActionBindingPair> _bindingPairs; //Field offset: 0x20
	private KeyboardControlBindings _bindings; //Field offset: 0x28
	private GameSetting _gameSetting; //Field offset: 0x30
	private GlobalUISoundModel _soundModel; //Field offset: 0x38

	public NullifyKeyBindingsInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public NullifyKeyBindingsInputUpdater Init(List<InputActionBindingPair> bindingPairs, KeyboardControlBindings bindings, GameSetting gameSetting, GlobalUISoundModel soundModel) { }

	protected virtual void OnUpdate() { }

}

