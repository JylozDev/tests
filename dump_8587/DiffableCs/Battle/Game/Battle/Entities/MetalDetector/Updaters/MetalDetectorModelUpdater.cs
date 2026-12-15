namespace Game.Battle.Entities.MetalDetector.Updaters;

public class MetalDetectorModelUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly MetalDetectorEntityModel _metalDetectorEntityModel; //Field offset: 0x18

	public MetalDetectorModelUpdater(MetalDetectorEntityModel metalDetectorEntityModel, ISetNow now) { }

	public override void Update() { }

}

