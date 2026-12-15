namespace Game.Battle.Entities.Car.Updaters;

public class CarDriverSexUpdater : IUpdater
{
	private readonly CarEntityView _view; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly VehicleSeatsModel _carSeatsModel; //Field offset: 0x20
	private bool _isMale; //Field offset: 0x28

	public CarDriverSexUpdater(CarEntityView view, IBattleEntitiesModel battleEntitiesModel, VehicleSeatsModel carSeatsModel) { }

	private bool IsDriverMaleOrEmpty() { }

	public override void Update() { }

}

