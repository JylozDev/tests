namespace Game.Battle.EntityModel.Player;

public class ProlongedActionProcessUpdater : IUpdater
{
	private readonly ProlongedActionProcessModel _prolongedActionProcessModel; //Field offset: 0x10
	private readonly List<IProlongedAction> _actions; //Field offset: 0x18

	public ProlongedActionProcessUpdater(BattleModel battleModel, BattleCharacterModel model, IBattleEntitiesModel battleEntitiesModel, INow now, BattleScreenContent content) { }

	public override void Update() { }

}

