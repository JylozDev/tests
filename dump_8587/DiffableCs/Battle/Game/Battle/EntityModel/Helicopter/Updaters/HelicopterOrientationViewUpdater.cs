namespace Game.Battle.EntityModel.Helicopter.Updaters;

public class HelicopterOrientationViewUpdater : IUpdater
{
	private readonly IRotationModel _rotationModel; //Field offset: 0x10
	private readonly HelicopterEntityView _view; //Field offset: 0x18

	public HelicopterOrientationViewUpdater(IRotationModel rotationModel, HelicopterEntityView view) { }

	public override void Update() { }

}

