namespace Game.Global.SettingsDialog.Updaters;

public class SliderAdditiveSettingUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public EqualityComparer<T> comparer; //Field offset: 0x0
		public IChangeBufferValue<T> mainSetting; //Field offset: 0x0
		public T mainValueToInactivateSlider; //Field offset: 0x0

		public <>c__DisplayClass4_0() { }

		internal bool <Init>b__0() { }

	}

	private SliderView _sliderView; //Field offset: 0x0
	private Func<Boolean> _isInteractableFunc; //Field offset: 0x0
	private IUpdater _sliderUpdater; //Field offset: 0x0
	private Nullable<Boolean> _isInteractable; //Field offset: 0x0

	public SliderAdditiveSettingUpdater`1() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SliderAdditiveSettingUpdater<T> Init(SliderView sliderView, IChangeBufferValue<T> mainSetting, IChangeBufferValue<Single> sliderSetting, Vector2 sliderRange, T mainValueToInactivateSlider, EqualityComparer<T> comparer, GlobalUISoundModel uiSoundModel, UpdaterPool updaterPool, IRegisterDisposable disposable, string format = "0.0", int digits = 1) { }

	public SliderAdditiveSettingUpdater<T> Init(SliderView sliderView, IChangeBufferValue<Single> sliderSetting, Vector2 sliderRange, Func<Boolean> isInteractableFunc, GlobalUISoundModel uiSoundModel, UpdaterPool updaterPool, IRegisterDisposable disposable, string format, int digits) { }

	protected virtual void OnUpdate() { }

}

