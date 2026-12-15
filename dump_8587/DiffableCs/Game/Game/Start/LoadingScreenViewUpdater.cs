namespace Game.Start;

public class LoadingScreenViewUpdater : IUpdater
{
	private const int _maxProgress = 100; //Field offset: 0x0
	private readonly BuiltInModel _builtInModel; //Field offset: 0x10
	private readonly StartLoadingModel _startLoadingModel; //Field offset: 0x18
	private readonly LoadingModel _loadingModel; //Field offset: 0x20
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x28
	private readonly LoadingScreenView _view; //Field offset: 0x30
	private readonly GameLoadingStepsViewDescription _gameLoadingStepsViewDescription; //Field offset: 0x38
	private readonly LoadingScreenBackgroundsViewDescription _loadingScreenBackgroundsViewDescription; //Field offset: 0x40
	private readonly LoadingScreenTipDescriptions _loadingScreenTipDescriptions; //Field offset: 0x48
	private LoadingScreenTipUpdater _tipUpdater; //Field offset: 0x50
	private bool _showDownloading; //Field offset: 0x58
	private bool _isLoadScreenVisible; //Field offset: 0x59
	private bool _wasInPrison; //Field offset: 0x5A
	private LoadingStepViewDescription _loadingStepViewDescription; //Field offset: 0x60
	private StartLoadingStepViewDescription _startLoadingStepViewDescription; //Field offset: 0x68

	public LoadingScreenViewUpdater(BuiltInModel builtInModel, ViewContainer viewContainer) { }

	private Sprite GetBackground() { }

	private static int ToBarProgress(int stepProgress, int min, int max) { }

	public override void Update() { }

	private void UpdateProgress() { }

}

