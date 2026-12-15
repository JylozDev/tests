namespace Game.Battle.EntityModel.Plot;

internal class PlotEntityUpdater : IUpdater
{
	private readonly IUpdater _updaters; //Field offset: 0x10

	public PlotEntityUpdater(PlotEntityModel plotEntityModel, IRegisterDisposable registerDisposable, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent screenContent, GlobalScreenContent globalScreenContent, IRoomConnection battleRoomConnection, LocationScreenViewModel locationScreenViewModel, PlotSlotModel plotSlotModel, ITargetSubsystem targetSubsystem, CrouchStandUpModel crouchStandUpModel, InputActions inputActions, Dictionary<Int32, IClientUpdater> plotColliderUpdaters, PhysicsSceneModel physicsSceneModel, UnityCastTargetSubsystemChecker checker, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool) { }

	public override void Update() { }

}

