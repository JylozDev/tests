namespace Game.Global.Sounds;

public class LoadingSoundStatesUpdater : IUpdater
{
	private readonly StartLoadingModel _startLoadingModel; //Field offset: 0x10
	private readonly LoadingModel _loadingModel; //Field offset: 0x18
	private readonly SpaceSoundModel _spaceSoundModel; //Field offset: 0x20
	private readonly LoadScreensModel _loadScreensModel; //Field offset: 0x28

	public LoadingSoundStatesUpdater(StartLoadingModel startLoadingModel, LoadingModel loadingModel, SpaceSoundModel spaceSoundModel, LoadScreensModel loadScreensModel) { }

	private bool ShouldBlockSoundState() { }

	public override void Update() { }

}

