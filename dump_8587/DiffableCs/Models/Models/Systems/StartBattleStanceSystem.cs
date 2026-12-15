namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"battleStanceModel", "shotEvent", "fireModel", "aimingModel", "aimStateModel", "meleeAttackModel", "breakColliderModel", "itemActionProcess", "weapon", "validation", null, null, null})]
public class StartBattleStanceSystem : System<ValueTuple`8<BattleStanceModel, IEventModel, FireModel, AimingModel, AimStateModel, MeleeAttackModel, BreakColliderModel, ValueTuple`3<ItemActionProcessModel, IWeaponModel, CharacterValidationModel>>>
{

	public StartBattleStanceSystem() { }

	protected virtual void Tick(ITick tick) { }

}

