namespace Game.Battle.Entities.KinematicObjectsController.Updaters;

public class KinematicObjectsControllerEntityModelUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public KinematicObjectsControllerEntityModelUpdater(KinematicObjectsControllerEntityModel entityModel, TimeModel timeModel, IBattleEntitiesModel battleEntitiesModel, LocationDescription locationDescription) { }

	public override void Update() { }

}

