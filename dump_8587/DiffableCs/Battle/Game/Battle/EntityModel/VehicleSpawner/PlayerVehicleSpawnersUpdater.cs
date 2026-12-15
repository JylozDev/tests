namespace Game.Battle.EntityModel.VehicleSpawner;

public class PlayerVehicleSpawnersUpdater : IUpdater
{
	private readonly IUpdater _updaters; //Field offset: 0x10

	public PlayerVehicleSpawnersUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, BattleModel battleModel, BattleScreenContent battleScreenContent, InputActions inputActions, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, IRoomConnection battleRoomConnection, IRegisterDisposable registerDisposable) { }

	private static void RegisterVehicleSpawner(int entityId, GlobalModel globalModel, GlobalScreenContent globalScreenContent, BattleModel battleModel, BattleScreenContent battleScreenContent, IRoomConnection battleRoomConnection, InputActions inputActions, ITargetSubsystem targetSubsystem, LocationVehicleSpawnPointDescription locationVehicle, VehicleTypeDescription vehicleTypeDescription, VehicleSpawnerView view, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

