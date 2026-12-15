namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"weapon", "weaponSpreadStateModel", "spreadModel", "characterController", "aiming", "crouchModel", "velocity", "description", null})]
public class WeaponSpreadArgsSystem : System<ValueTuple`8<IWeaponModel, WeaponSpreadArgsModel, IPrimitiveModel`1<Single>, CharacterControllerModel, AimingModel, CrouchModel, CharacterVelocityModel, ValueTuple`1<BattleCharacterConfig>>>
{

	public WeaponSpreadArgsSystem() { }

	private float Clamp(float value, float min, float max) { }

	private WeaponStateSpread GetStateSpread(WeaponSpread weaponSpread, CharacterControllerModel characterController, CrouchModel crouchModel, CharacterVelocityModel velocity, BattleCharacterConfig config, AimingModel aiming) { }

	protected virtual void Tick(ITick tick) { }

}

