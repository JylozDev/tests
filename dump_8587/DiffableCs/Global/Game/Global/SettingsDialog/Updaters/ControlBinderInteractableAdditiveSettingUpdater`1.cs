namespace Game.Global.SettingsDialog.Updaters;

public class ControlBinderInteractableAdditiveSettingUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public EqualityComparer<T> comparer; //Field offset: 0x0
		public IChangeBufferValue<T> mainSetting; //Field offset: 0x0
		public T mainValueToInactivate; //Field offset: 0x0

		public <>c__DisplayClass3_0() { }

		internal bool <Init>b__0() { }

	}

	private ControlActionBinderView _view; //Field offset: 0x0
	private Func<Boolean> _isInteractableFunc; //Field offset: 0x0
	private Nullable<Boolean> _isInteractable; //Field offset: 0x0

	public ControlBinderInteractableAdditiveSettingUpdater`1() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ControlBinderInteractableAdditiveSettingUpdater<T> Init(ControlActionBinderView view, IChangeBufferValue<T> mainSetting, T mainValueToInactivate, EqualityComparer<T> comparer) { }

	public ControlBinderInteractableAdditiveSettingUpdater<T> Init(ControlActionBinderView view, Func<Boolean> isInteractableFunc) { }

	protected virtual void OnUpdate() { }

}

