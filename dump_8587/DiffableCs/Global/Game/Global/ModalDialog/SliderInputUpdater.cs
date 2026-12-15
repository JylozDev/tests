namespace Game.Global.ModalDialog;

public class SliderInputUpdater : UpdaterPoolItem, IUpdater
{
	private SliderModel _sliderModel; //Field offset: 0x20
	private SliderView _sliderView; //Field offset: 0x28

	public SliderInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SliderInputUpdater Init(SliderModel sliderModel, SliderView sliderView) { }

	protected virtual void OnUpdate() { }

}

