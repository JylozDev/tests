namespace Game.Battle.Player;

public class PlayerAutoLootInputUpdater : IUpdater
{
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private bool _wasSent; //Field offset: 0x20

	public PlayerAutoLootInputUpdater(BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel) { }

	private void StartLootEntity(IEntityModel entityModel) { }

	public override void Update() { }

}

