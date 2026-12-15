namespace UI;

public class HoldPointerButtonProgressUpdater : UpdaterPoolItem, IUpdater
{
	private InputAction _holdAction; //Field offset: 0x20
	private HoldPointerButtonView _buttonView; //Field offset: 0x28
	private bool _focusOnPress; //Field offset: 0x30
	private bool _simulatePointerUpDown; //Field offset: 0x31
	private bool _wasPressed; //Field offset: 0x32

	public HoldPointerButtonProgressUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public HoldPointerButtonProgressUpdater Init(InputAction holdAction, HoldPointerButtonView buttonView, bool focusOnPress, bool simulatePointerUpDown) { }

	protected virtual void OnUpdate() { }

}

