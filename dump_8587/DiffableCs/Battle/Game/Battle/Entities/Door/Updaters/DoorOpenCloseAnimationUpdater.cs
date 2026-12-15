namespace Game.Battle.Entities.Door.Updaters;

public class DoorOpenCloseAnimationUpdater : IStoppedUpdater
{
	private readonly DoorModel _doorModel; //Field offset: 0x10
	private readonly DoorEntityView _view; //Field offset: 0x18
	private DoorStateDescription _wasState; //Field offset: 0x20

	public DoorOpenCloseAnimationUpdater(DoorModel doorModel, DoorEntityView view) { }

	public override void Stop() { }

	public override void Update() { }

}

