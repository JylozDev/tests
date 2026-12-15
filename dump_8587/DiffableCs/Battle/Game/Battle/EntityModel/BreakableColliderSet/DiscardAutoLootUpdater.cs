namespace Game.Battle.EntityModel.BreakableColliderSet;

public class DiscardAutoLootUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly AutoLootAfterBreakColliderModel _autoLootAfterBreak; //Field offset: 0x18
	private readonly BattleCharacterModel _character; //Field offset: 0x20

	public DiscardAutoLootUpdater(IBattleEntitiesModel battleEntitiesModel, AutoLootAfterBreakColliderModel autoLootAfterBreak, BattleCharacterModel character) { }

	public override void Update() { }

}

