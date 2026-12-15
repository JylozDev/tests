namespace Game.Global.Sounds;

public class SliderButtonSoundUpdater : UpdaterPoolItem, IUpdater
{
	private GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private PointerHoverButtonView _buttonSlider; //Field offset: 0x28
	private bool _isTouch; //Field offset: 0x30

	public SliderButtonSoundUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SliderButtonSoundUpdater Init(GlobalUISoundModel uiSoundModel, PointerHoverButtonView buttonSlider) { }

	protected virtual void OnUpdate() { }

}

