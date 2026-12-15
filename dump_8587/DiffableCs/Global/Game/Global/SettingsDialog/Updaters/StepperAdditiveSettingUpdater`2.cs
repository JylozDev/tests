namespace Game.Global.SettingsDialog.Updaters;

public class StepperAdditiveSettingUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public EqualityComparer<TMain> comparer; //Field offset: 0x0
		public IChangeBufferValue<TMain> mainSetting; //Field offset: 0x0
		public TMain mainValueToInactivateStepper; //Field offset: 0x0

		public <>c__DisplayClass4_0() { }

		internal bool <Init>b__0() { }

	}

	private StepperView _stepperView; //Field offset: 0x0
	private Func<Boolean> _isInteractableFunc; //Field offset: 0x0
	private IUpdater _stepperUpdater; //Field offset: 0x0
	private Nullable<Boolean> _isInteractable; //Field offset: 0x0

	public StepperAdditiveSettingUpdater`2() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public StepperAdditiveSettingUpdater<TMain, TSetting> Init(StepperView stepperView, IChangeBufferValue<TMain> mainSetting, IChangeBufferValue<TSetting> stepperSetting, TMain mainValueToInactivateStepper, EqualityComparer<TMain> comparer, LocalizedString[] localizedStrings, UpdaterPool updaterPool, IRegisterDisposable disposable, bool inverse = false) { }

	public StepperAdditiveSettingUpdater<TMain, TSetting> Init(StepperView stepperView, IChangeBufferValue<TSetting> stepperSetting, LocalizedString[] localizedStrings, Func<Boolean> isInteractableFunc, UpdaterPool updaterPool, IRegisterDisposable disposable, bool inverse) { }

	protected virtual void OnUpdate() { }

	private bool UpdateInteractable() { }

}

