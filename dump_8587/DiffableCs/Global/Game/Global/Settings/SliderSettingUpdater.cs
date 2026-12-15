namespace Game.Global.Settings;

public class SliderSettingUpdater : UpdaterPoolItem, IUpdater
{
	private SliderView _slider; //Field offset: 0x20
	private IChangeBufferValue<Single> _setting; //Field offset: 0x28
	private GlobalUISoundModel _uiSoundModel; //Field offset: 0x30
	private float _oldValue; //Field offset: 0x38
	private float _factor; //Field offset: 0x3C
	private bool _isTouch; //Field offset: 0x40

	public SliderSettingUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SliderSettingUpdater Init(SliderView slider, IChangeBufferValue<Single> setting, Vector2 range, GlobalUISoundModel uiSoundModel, string format = "0.0", int digits = 1) { }

	protected virtual void OnUpdate() { }

}

