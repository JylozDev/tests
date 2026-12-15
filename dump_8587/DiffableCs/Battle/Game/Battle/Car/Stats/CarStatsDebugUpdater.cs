namespace Game.Battle.Car.Stats;

public class CarStatsDebugUpdater : IUpdater
{
	private readonly CarStatsDebugView _view; //Field offset: 0x10
	private readonly CarStatsDebugModel _carStatsModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private bool _isInsideCar; //Field offset: 0x30

	public CarStatsDebugUpdater(CarStatsDebugView view, CarStatsDebugModel carStatsModel, BattleModel battleModel) { }

	public override void Update() { }

}

