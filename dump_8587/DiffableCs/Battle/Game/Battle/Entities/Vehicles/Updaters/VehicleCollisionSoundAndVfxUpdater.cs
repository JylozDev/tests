namespace Game.Battle.Entities.Vehicles.Updaters;

public class VehicleCollisionSoundAndVfxUpdater : IUpdater
{
	private readonly PhysicsBodyId _vehicleBodyId; //Field offset: 0x10
	private readonly IVehiclesCollisionsModel _vehiclesCollisionModel; //Field offset: 0x18
	private readonly SurfaceTypeViewDescriptions _surfaceTypeViewDescriptions; //Field offset: 0x20
	private readonly ParticleSpawner _particleSpawner; //Field offset: 0x28
	private readonly GameObject _soundEmitter; //Field offset: 0x30
	private HashSet<Byte> _lastContacts; //Field offset: 0x38
	private HashSet<Byte> _currentContacts; //Field offset: 0x40

	public VehicleCollisionSoundAndVfxUpdater(PhysicsBodyId vehicleBodyId, IVehiclesCollisionsModel vehiclesCollisionModel, BattleScreenContent battleScreenContent, GameObject soundEmitter, LocationDescription locationDescription) { }

	private void PlaySound(Event soundEvent) { }

	private void PlayVfx(IComponentInstantiateContent<ParticleSystem> pool, Vector3 position, Vector3 normal) { }

	public override void Update() { }

}

