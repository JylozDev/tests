namespace UI;

public class RadioGroupViewUpdater : UpdaterPoolItem, IUpdater
{
	private RadioGroupView _view; //Field offset: 0x20
	private Func<Int32> _getValue; //Field offset: 0x28
	private int _togglesCount; //Field offset: 0x30

	public RadioGroupViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public RadioGroupViewUpdater Init(RadioGroupView view, LocalizedString[] labels, Func<Int32> getValue) { }

	protected virtual void OnUpdate() { }

}

