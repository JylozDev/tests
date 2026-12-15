namespace Game.Network;

public class RegionSwitchProcessingUpdater : IUpdater
{
	private const long _timeout = 120000; //Field offset: 0x0
	private readonly GameModel _gameModel; //Field offset: 0x10
	private readonly ProcessingScreenModel _processingScreenModel; //Field offset: 0x18
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x20
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x28
	private readonly UserRegionModel _userRegionModel; //Field offset: 0x30
	private readonly EndGameModel _endGameModel; //Field offset: 0x38
	private readonly INow _userNow; //Field offset: 0x40
	private readonly NotInstantiateLoadedContent<GlobalScreenContent> _globalScreenContent; //Field offset: 0x48
	private readonly InputActions _inputActions; //Field offset: 0x50
	private bool _wasStarted; //Field offset: 0x58
	private long _startTime; //Field offset: 0x60

	public RegionSwitchProcessingUpdater(GameModel gameModel, NotInstantiateLoadedContent<GlobalScreenContent> globalScreenContent, InputActions inputActions) { }

	private bool IsLeaveRegionRejected() { }

	private void OpenSwitchFailedDialog() { }

	private void QuitGame() { }

	public override void Update() { }

}

