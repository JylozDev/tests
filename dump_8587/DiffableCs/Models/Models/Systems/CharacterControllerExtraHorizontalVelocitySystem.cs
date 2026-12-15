namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"character", "airControlAcceleration", "airControlMaxVelocity", "battleCharacterDamageZone"})]
public class CharacterControllerExtraHorizontalVelocitySystem : System<ValueTuple`4<CharacterControllerModel, Single, Single, BattleCharacterDamageZoneModel>>
{
	private const float _eps = 1E-08; //Field offset: 0x0
	private readonly float _tickDeltaTime; //Field offset: 0x38

	public CharacterControllerExtraHorizontalVelocitySystem(float tickDeltaTime) { }

	private void RecalculateAirControlVelocity(CharacterControllerModel character, float airControlAcceleration, float airControlMaxVelocity, float oldAirControlVelocityX, float oldAirControlVelocityZ, out float airControlVelocityX, out float airControlIntegratedVelocityX, out float airControlVelocityZ, out float airControlIntegratedVelocityZ) { }

	private void SetAirControlVelocity(CharacterControllerModel character, float airControlVelocityX, float airControlIntegratedVelocityX, float airControlVelocityZ, float airControlIntegratedVelocityZ) { }

	protected virtual void Tick(ITick tick) { }

	private void UpdateAirMovementHorizontalVelocity(CharacterControllerModel character, float airControlAcceleration, float airControlMaxVelocity) { }

	private void UpdateBunnyHopMovementHorizontalVelocity(CharacterControllerModel character, float airControlAcceleration, float airControlMaxVelocity) { }

	private void UpdateDisabledMovementHorizontalVelocity(CharacterControllerModel character) { }

	private void UpdateGroundMovementHorizontalVelocity(CharacterControllerModel character) { }

	private void UpdateSwimmingMovementHorizontalVelocity(CharacterControllerModel character) { }

}

