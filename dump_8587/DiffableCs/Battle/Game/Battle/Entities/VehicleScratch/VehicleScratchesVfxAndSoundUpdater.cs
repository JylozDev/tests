namespace Game.Battle.Entities.VehicleScratch;

public class VehicleScratchesVfxAndSoundUpdater : IUpdater
{
	private class EventComparer : IEqualityComparer<Event>
	{

		public EventComparer() { }

		public override bool Equals(Event x, Event y) { }

		public override int GetHashCode(Event obj) { }

	}

	private const float _thresholdSqr = 0,04; //Field offset: 0x0
	private readonly PhysicsBodyId _vehicleBodyId; //Field offset: 0x10
	private readonly IVehiclesCollisionsModel _vehiclesCollisionModel; //Field offset: 0x18
	private readonly VehicleScratch[] _vehicleScratches; //Field offset: 0x20
	private readonly Dictionary<Event, Int32> _surfaceScratchSounds; //Field offset: 0x28
	private readonly SurfaceTypeViewDescriptions _surfaceTypeViewDescriptions; //Field offset: 0x30
	private readonly GameObject _soundEmitter; //Field offset: 0x38
	private readonly EventComparer _comparer; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48

	public VehicleScratchesVfxAndSoundUpdater(PhysicsBodyId vehicleBodyId, IVehiclesCollisionsModel vehiclesCollisionModel, SurfaceTypeViewDescriptions surfaceTypeViewDescriptions, GameObject soundEmitter, INow now, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__9_0() { }

	private bool CheckScratchContactExists(in Vector3 localPosition, out int index) { }

	private void Dispose(ref VehicleScratch vehicleScratch) { }

	private void TryDisposeSound(ref VehicleScratch vehicleScratch) { }

	private void TryDisposeVfx(ref VehicleScratch vehicleScratch) { }

	public override void Update() { }

	private void UpdateScratchData(long now) { }

	private void UpdateVfxAndSound(long now) { }

}

