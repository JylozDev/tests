namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"targetAiming", "aiming", "aimState", "sprint", "reloadIntention", "reload", "weapon", "validationModel", "characterControllerModel", "meleeAttackModel", "breakCollider", null, null, null, null})]
public class StartAimStateSystem : System<ValueTuple`8<IPrimitiveModel`1<Boolean>, AimingModel, AimStateModel, SprintModel, IntentionModel, WeaponReloadModel, IWeaponModel, ValueTuple`4<CharacterValidationModel, CharacterControllerModel, MeleeAttackModel, BreakColliderModel>>>
{

	public StartAimStateSystem() { }

	private void StopAiming(AimingModel aiming, AimStateModel aimState, WeaponDescription weapon, long now) { }

	protected virtual void Tick(ITick tick) { }

}

