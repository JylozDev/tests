namespace Game.Battle.Inputs;

public class SurrenderOrderInputUpdater : IUpdater
{
	private readonly InputModel _surrenderInputModel; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28

	public SurrenderOrderInputUpdater(InputModel surrenderInputModel, BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel, INow now) { }

	public override void Update() { }

}

