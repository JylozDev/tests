namespace UI;

public class RadioGroupInputUpdater : UpdaterPoolItem, IUpdater
{
	private RadioGroupView _view; //Field offset: 0x20
	private Action<Int32> _onClick; //Field offset: 0x28

	public RadioGroupInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public RadioGroupInputUpdater Init(RadioGroupView view, Action<Int32> onClick) { }

	protected virtual void OnUpdate() { }

}

