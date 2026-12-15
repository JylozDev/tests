namespace Game.Global.Settings;

public class CloseSettingsButtonUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public GameSetting gameSetting; //Field offset: 0x10
		public ModalDialogModel modalDialogModel; //Field offset: 0x18
		public ScreenModel settingsDialog; //Field offset: 0x20

		public <>c__DisplayClass12_0() { }

		internal void <OpenConfirmCancelDialog>b__0() { }

		internal void <OpenConfirmCancelDialog>b__1() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private ModalDialogModel _modalDialogModel; //Field offset: 0x28
	private CompositeButtonView _buttonView; //Field offset: 0x30
	private GameSetting _gameSetting; //Field offset: 0x38
	private ScreenModel _settingsDialog; //Field offset: 0x40
	private SettingsKeys _settingsKeys; //Field offset: 0x48
	private GlobalLocalizationKeys _globalLocalization; //Field offset: 0x50
	private InputActions _inputActions; //Field offset: 0x58
	private ModalDialogData _openedDialogData; //Field offset: 0x60

	public CloseSettingsButtonUpdater() { }

	private static void Cancel(GameSetting gameSetting, ModalDialogModel modalDialogModel, ScreenModel settingsDialog) { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CloseSettingsButtonUpdater Init(ModalDialogModel modalDialogModel, CompositeButtonView buttonView, GameSetting gameSetting, ScreenModel settingsDialog, SettingsKeys settingsKeys, GlobalLocalizationKeys globalLocalization, InputActions inputActions) { }

	protected virtual void OnUpdate() { }

	private void OpenConfirmCancelDialog() { }

	private static void Submit(GameSetting gameSetting, ModalDialogModel modalDialogModel, ScreenModel settingsDialog) { }

}

