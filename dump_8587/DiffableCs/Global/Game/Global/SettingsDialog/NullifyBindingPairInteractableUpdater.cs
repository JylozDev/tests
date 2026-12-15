namespace Game.Global.SettingsDialog;

public class NullifyBindingPairInteractableUpdater : UpdaterPoolItem, IUpdater
{
	private List<InputActionBindingPair> _inputActionBindingPairs; //Field offset: 0x20

	public NullifyBindingPairInteractableUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public NullifyBindingPairInteractableUpdater Init(List<InputActionBindingPair> inputActionBindingPairs) { }

	protected virtual void OnUpdate() { }

}

