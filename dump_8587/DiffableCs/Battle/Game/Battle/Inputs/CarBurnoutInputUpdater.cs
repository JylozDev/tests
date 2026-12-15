namespace Game.Battle.Inputs;

public class CarBurnoutInputUpdater : IUpdater
{
	private readonly InputModel _carBurnoutInputModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x20

	public CarBurnoutInputUpdater(InputModel carBurnoutInputModel, IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel) { }

	public override void Update() { }

}

