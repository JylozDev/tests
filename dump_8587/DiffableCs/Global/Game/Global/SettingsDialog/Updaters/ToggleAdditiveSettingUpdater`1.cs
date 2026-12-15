namespace Game.Global.SettingsDialog.Updaters;

public class ToggleAdditiveSettingUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public EqualityComparer<T> comparer; //Field offset: 0x0
		public IChangeBufferValue<T> mainSetting; //Field offset: 0x0
		public T mainValueToInactivateToggle; //Field offset: 0x0

		public <>c__DisplayClass7_0() { }

		internal bool <Init>b__0() { }

	}

	private IChangeBufferValue<Boolean> _toggleSetting; //Field offset: 0x0
	private bool _toggleInactiveValue; //Field offset: 0x0
	private ToggleStateView _toggle; //Field offset: 0x0
	private Func<Boolean> _isInteractableFunc; //Field offset: 0x0
	private GlobalUISoundModel _uiSoundModel; //Field offset: 0x0
	private bool _toggleValue; //Field offset: 0x0
	private bool _isInteractable; //Field offset: 0x0

	public ToggleAdditiveSettingUpdater`1() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ToggleAdditiveSettingUpdater<T> Init(ToggleStateView toggle, IChangeBufferValue<T> mainSetting, IChangeBufferValue<Boolean> toggleSetting, T mainValueToInactivateToggle, bool toggleInactiveValue, EqualityComparer<T> comparer, GlobalUISoundModel uiSoundModel) { }

	public ToggleAdditiveSettingUpdater<T> Init(ToggleStateView toggle, IChangeBufferValue<Boolean> toggleSetting, bool toggleInactiveValue, Func<Boolean> isInteractableFunc, GlobalUISoundModel uiSoundModel) { }

	protected virtual void OnUpdate() { }

	private void UpdateValues() { }

}

