namespace Game.Battle.EntityModel.Car;

public class SpawnCarClearWaterUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly CarModel _serverModel; //Field offset: 0x18
	private readonly TimelineTimeOffsetModel _carTimeOffset; //Field offset: 0x20
	private readonly CarSoakingView _carSoakingView; //Field offset: 0x28
	private long _last; //Field offset: 0x30

	public SpawnCarClearWaterUpdater(IBattleEntitiesModel battleEntitiesModel, CarModel serverModel, TimelineTimeOffsetModel carTimeOffset, CarSoakingView carSoakingView) { }

	public override void Update() { }

}

