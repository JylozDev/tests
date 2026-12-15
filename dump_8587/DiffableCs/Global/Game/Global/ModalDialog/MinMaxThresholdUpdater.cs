namespace Game.Global.ModalDialog;

public class MinMaxThresholdUpdater : UpdaterPoolItem, IUpdater
{
	private MinMaxSliderModel _minMaxSlider; //Field offset: 0x20
	private MinMaxSliderView _view; //Field offset: 0x28

	public MinMaxThresholdUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MinMaxThresholdUpdater Init(MinMaxSliderModel minMaxSlider, MinMaxSliderView view) { }

	protected virtual void OnUpdate() { }

}

