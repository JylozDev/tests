namespace Game.Battle.Inputs;

public class PointerButtonDelayInputUpdater : UpdaterPoolItem, IUpdater
{
	internal enum TriggerMode : int
	{
		Hover = 0,
		Press = 1,
	}

	private InputModel _inputModel; //Field offset: 0x20
	private PointerButtonView _button; //Field offset: 0x28
	private TriggerMode _triggerMode; //Field offset: 0x30
	private float _delayTime; //Field offset: 0x34

	public PointerButtonDelayInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public PointerButtonDelayInputUpdater Init(InputModel inputModel, PointerButtonView button, TriggerMode triggerMode, float delayTime) { }

	protected virtual void OnUpdate() { }

}

