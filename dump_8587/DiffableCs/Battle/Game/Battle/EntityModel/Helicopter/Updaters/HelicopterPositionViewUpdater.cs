namespace Game.Battle.EntityModel.Helicopter.Updaters;

public class HelicopterPositionViewUpdater : IUpdater
{
	private readonly IMovementModel _positionModel; //Field offset: 0x10
	private readonly HelicopterEntityView _view; //Field offset: 0x18

	public HelicopterPositionViewUpdater(IMovementModel positionModel, HelicopterEntityView view) { }

	public override void Update() { }

}

