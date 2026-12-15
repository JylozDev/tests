namespace Game.Global.SettingsDialog.Updaters;

public class InputFieldAdditiveSettingUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public EqualityComparer<T> comparer; //Field offset: 0x0
		public IChangeBufferValue<T> mainSetting; //Field offset: 0x0
		public T mainValueToInactivateInputField; //Field offset: 0x0

		public <>c__DisplayClass4_0`1() { }

		internal bool <Init>b__0() { }

	}

	private InputFieldView _inputField; //Field offset: 0x20
	private IUpdater _inputFieldUpdater; //Field offset: 0x28
	private Func<Boolean> _isInteractableFunc; //Field offset: 0x30
	private Nullable<Boolean> _isInteractable; //Field offset: 0x38

	public InputFieldAdditiveSettingUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InputFieldAdditiveSettingUpdater Init(InputFieldView inputField, IChangeBufferValue<T> mainSetting, IChangeBufferValue<String> setting, T mainValueToInactivateInputField, EqualityComparer<T> comparer, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	public InputFieldAdditiveSettingUpdater Init(InputFieldView inputField, IChangeBufferValue<String> setting, UpdaterPool updaterPool, Func<Boolean> isInteractableFunc, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

}

