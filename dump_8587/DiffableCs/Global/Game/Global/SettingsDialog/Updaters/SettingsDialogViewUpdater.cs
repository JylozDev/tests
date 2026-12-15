namespace Game.Global.SettingsDialog.Updaters;

public class SettingsDialogViewUpdater : UpdaterPoolItem, IUpdater
{
	private enum ButtonColorState : int
	{
		Active = 0,
		InActive = 1,
	}

	private SettingsDialogModel _dialogModel; //Field offset: 0x20
	private CompositeButtonView _suicideButton; //Field offset: 0x28
	private StateGraphicColor _suicideState; //Field offset: 0x30
	private MinSecTimerView _suicideTimer; //Field offset: 0x38
	private CompositeButtonView _surrenderFederalButton; //Field offset: 0x40
	private StateGraphicColor _surrenderFederalState; //Field offset: 0x48
	private CompositeButtonView _skipTutorialButton; //Field offset: 0x50
	private StateElementBase _skipTutorialStateElement; //Field offset: 0x58
	private CompositeButtonView _changeRegionButton; //Field offset: 0x60
	private StateGraphicColor _changeRegionState; //Field offset: 0x68
	private SettingsElementView _changeRegionSettingsElement; //Field offset: 0x70
	private SwitchRealmViewDescription _switchRealmViewDescription; //Field offset: 0x78
	private TutorialModel _tutorialModel; //Field offset: 0x80
	private Nullable<Boolean> _cooldownActive; //Field offset: 0x88
	private string _lastRegion; //Field offset: 0x90
	private UserRegionModel _userRegionModel; //Field offset: 0x98
	private NetworkStatusModel _networkStatusModel; //Field offset: 0xA0
	private Nullable<Boolean> _changeRegionIsInteractive; //Field offset: 0xA8
	private Locale _lastLocale; //Field offset: 0xB0

	public SettingsDialogViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SettingsDialogViewUpdater Init(GlobalModel globalModel, NetworkStatusModel networkStatusModel, CompositeButtonView suicideButton, StateGraphicColor suicideState, MinSecTimerView suicideTimer, CompositeButtonView surrenderFederalButton, StateGraphicColor surrenderFederalState, CompositeButtonView skipTutorialButtonView, StateElementBase skipTutorialStateElement, CompositeButtonView changeRegionButton, StateGraphicColor changeRegionState, SettingsElementView changeRegionSettingsElement, GlobalScreenContent globalScreenContent) { }

	protected virtual void OnUpdate() { }

}

