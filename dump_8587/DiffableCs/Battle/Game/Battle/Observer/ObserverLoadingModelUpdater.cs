namespace Game.Battle.Observer;

public class ObserverLoadingModelUpdater : IUpdater
{
	private readonly LoadingModel _loadingModel; //Field offset: 0x10
	private bool _initialized; //Field offset: 0x18

	public ObserverLoadingModelUpdater(LoadingModel loadingModel) { }

	public override void Update() { }

}

