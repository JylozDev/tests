namespace Game.Battle.Entities.MetalDetector.Updaters;

public class MetalDetectorViewUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public MetalDetectorViewUpdater(MetalDetectorEntityModel entityModel, IRegisterDisposable registerDisposable, LocationScreenViewModel locationScreenViewModel) { }

	public override void Update() { }

}

