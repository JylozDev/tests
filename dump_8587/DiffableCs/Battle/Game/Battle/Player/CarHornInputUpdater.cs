namespace Game.Battle.Player;

public class CarHornInputUpdater : IUpdater
{
	private readonly InputModel _carHornInputModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x20

	public CarHornInputUpdater(InputModel carHornInputModel, IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel) { }

	public override void Update() { }

}

