namespace Game.Battle.Entities.KinematicObjectsController.Updaters;

public class KinematicObjectsControllerEntityTransformViewUpdater : IStoppedUpdater
{
	private readonly KinematicObjectsControllerDescription _description; //Field offset: 0x10
	private readonly KinematicObjectsControllerClientModel _clientModel; //Field offset: 0x18
	private readonly KinematicObjectsControllerView _view; //Field offset: 0x20

	public KinematicObjectsControllerEntityTransformViewUpdater(KinematicObjectsControllerDescription description, KinematicObjectsControllerClientModel clientModel, KinematicObjectsControllerView view) { }

	public override void Stop() { }

	public override void Update() { }

}

