namespace Game.Battle.EntityModel.BreakableColliderSet;

public class BreakableColliderAutoLootStartUpdater : IStoppedUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly BreakColliderModel _breakColliderModel; //Field offset: 0x20
	private readonly BreakableColliderModel _breakableColliderServerModel; //Field offset: 0x28
	private readonly MeleeAttackModel _meleeAttack; //Field offset: 0x30
	private readonly IEntityModel _lootEntity; //Field offset: 0x38

	public BreakableColliderAutoLootStartUpdater(IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, BreakableColliderModel breakableColliderModel, IEntityModel lootEntity) { }

	public override void Stop() { }

	public override void Update() { }

}

