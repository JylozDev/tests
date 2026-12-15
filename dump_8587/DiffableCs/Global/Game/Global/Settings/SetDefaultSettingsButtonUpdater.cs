namespace Game.Global.Settings;

public class SetDefaultSettingsButtonUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public ModalDialogModel modalDialogModel; //Field offset: 0x10
		public GameSetting gameSetting; //Field offset: 0x18

		public <>c__DisplayClass11_0() { }

		internal void <OpenConfirmCancelDialog>b__0() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private ModalDialogModel _modalDialogModel; //Field offset: 0x28
	private ClickButtonView _buttonView; //Field offset: 0x30
	private InputActions _inputActions; //Field offset: 0x38
	private GameSetting _gameSetting; //Field offset: 0x40
	private SettingsKeys _settingsKeys; //Field offset: 0x48
	private GlobalLocalizationKeys _globalLocalization; //Field offset: 0x50
	private ModalDialogData _openedDialogData; //Field offset: 0x58

	public SetDefaultSettingsButtonUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SetDefaultSettingsButtonUpdater Init(ModalDialogModel modalDialogModel, ClickButtonView buttonView, InputActions inputActions, GameSetting gameSetting, SettingsKeys settingsKeys, GlobalLocalizationKeys globalLocalization) { }

	protected virtual void OnUpdate() { }

	private void OpenConfirmCancelDialog() { }

	private static void Submit(ModalDialogModel modalDialogModel, GameSetting gameSetting) { }

}

