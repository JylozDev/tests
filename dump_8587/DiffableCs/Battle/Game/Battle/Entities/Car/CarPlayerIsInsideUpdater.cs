namespace Game.Battle.Entities.Car;

public class CarPlayerIsInsideUpdater : IUpdater
{
	private readonly CarEntityModel _carEntityModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18

	public CarPlayerIsInsideUpdater(CarEntityModel carEntityModel, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

