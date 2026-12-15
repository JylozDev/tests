namespace Game.Global.SettingsDialog.Updaters;

public class SoundDevicesAdditiveStepperUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public EqualityComparer<T> comparer; //Field offset: 0x0
		public IChangeBufferValue<T> mainSetting; //Field offset: 0x0
		public T mainValueToInactivateStepper; //Field offset: 0x0

		public <>c__DisplayClass4_0() { }

		internal bool <Init>b__0() { }

	}

	private StepperView _stepperView; //Field offset: 0x0
	private Func<Boolean> _isInteractableFunc; //Field offset: 0x0
	private IUpdater _stepperUpdater; //Field offset: 0x0
	private Nullable<Boolean> _isInteractable; //Field offset: 0x0

	public SoundDevicesAdditiveStepperUpdater`1() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SoundDevicesAdditiveStepperUpdater<T> Init(StepperView stepperView, GameSetting gameSettings, IChangeBufferValue<String> deviceSetting, List<String> devices, LocalizedString defaultDeviceLocalizedString, IChangeBufferValue<T> mainSetting, T mainValueToInactivateStepper, EqualityComparer<T> comparer, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	public SoundDevicesAdditiveStepperUpdater<T> Init(StepperView stepperView, GameSetting gameSettings, IChangeBufferValue<String> deviceSetting, List<String> devices, LocalizedString defaultDeviceLocalizedString, Func<Boolean> isInteractableFunc, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

}

