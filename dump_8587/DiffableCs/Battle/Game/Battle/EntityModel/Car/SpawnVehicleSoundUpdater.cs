namespace Game.Battle.EntityModel.Car;

public class SpawnVehicleSoundUpdater : IUpdater
{
	private const long _timeDiff = 200; //Field offset: 0x0
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly GameObject _soundEmitter; //Field offset: 0x18
	private readonly Event _spawnEvent; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly VehicleOwnerModel _characterOwnerModel; //Field offset: 0x30
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x38
	private long _last; //Field offset: 0x40

	public SpawnVehicleSoundUpdater(IBattleEntitiesModel battleEntitiesModel, GameObject soundEmitter, Event spawnEvent, INow now, IRegisterDisposable registerDisposable, VehicleOwnerModel characterOwnerModel, PublicIdModel publicIdModel) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	public override void Update() { }

}

