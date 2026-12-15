namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"startReloadEvent", "weaponReload", "reloadIntention", "aiming", "aimStateModel", "sprintModel", "fireModel", "stateModel", "reloadParamsModel", "interruptModel", "meleeAttackModel", "validationModel", null, null, null, null, null})]
public class StartReloadSystem : System<ValueTuple`8<IEventModel, WeaponReloadModel, IntentionModel, AimingModel, AimStateModel, SprintModel, FireModel, ValueTuple`5<IBattleCharacterStateModel, ReloadParamsModel, CharacterInterruptModel, MeleeAttackModel, CharacterValidationModel>>>
{
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x38

	public StartReloadSystem(IWorldInterruptModel worldInterruptModel) { }

	protected virtual void Tick(ITick tick) { }

}

