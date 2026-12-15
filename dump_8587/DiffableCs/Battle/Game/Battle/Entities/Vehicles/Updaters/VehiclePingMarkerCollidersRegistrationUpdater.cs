namespace Game.Battle.Entities.Vehicles.Updaters;

public class VehiclePingMarkerCollidersRegistrationUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly PingMarkerCollidersModel _pingMarkerCollidersModel; //Field offset: 0x18
	private readonly HashSet<Collider> _vehicleColliders; //Field offset: 0x20
	private readonly int _serverId; //Field offset: 0x28
	private readonly PingMarkTypeDescription _pingMarkTypeDescription; //Field offset: 0x30
	private bool _needRegisterColliders; //Field offset: 0x38

	public VehiclePingMarkerCollidersRegistrationUpdater(IBattleEntitiesModel battleEntitiesModel, PingMarkerCollidersModel pingMarkerCollidersModel, HashSet<Collider> vehicleColliders, int serverId, PingMarkTypeDescription pingMarkTypeDescription, IRegisterDisposable registerDisposable) { }

	private bool GetNeedRegisterColliders(PlayerEntityModel player) { }

	private void RegisterColliders() { }

	private void UnregisterColliders() { }

	public override void Update() { }

}

