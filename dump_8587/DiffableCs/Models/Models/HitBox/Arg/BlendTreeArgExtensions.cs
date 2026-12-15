namespace Models.HitBox.Arg;

public static class BlendTreeArgExtensions
{

	public static float CalculateAimY(float pitchAbsThreshold, bool isArmed, BattleStanceDescription battleStance, bool isBreakColliderActive, float pitch, float prevAimY, float lerpSpeed) { }

	public static float CalculateAimYArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel) { }

	public static void CalculateArgs(ReadOnlySpan<BlendTreeArg> args, long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel, Span<Single> argsCalculated) { }

	public static float CalculateArmed(BattleCharacterModel character, float armedPrev, float changeSpeed) { }

	public static float CalculateArmedArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel) { }

	public static float CalculateBaseSpeedForRelativeVelocity(CharacterControllerStateDescription characterControllerState, CharacterSpeedModel speed) { }

	public static float CalculateBoxingArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel) { }

	public static float CalculateCarInputX(CarModel car) { }

	public static float CalculateCarInputZ(CarModel car) { }

	public static float CalculateCrouch(long now, BattleCharacterConfig battleCharacterConfig, bool isInTransition, bool isCrouching, long transitionEndTs) { }

	public static float CalculateCrouch(long now, BattleCharacterConfig battleCharacterConfig, CrouchModel crouchModel) { }

	public static float CalculateCrouchArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel) { }

	public static float CalculateHelicopterInputX(HelicopterModel helicopter) { }

	public static float CalculateHelicopterInputY(HelicopterModel helicopter) { }

	public static float CalculateHelicopterInputZ(HelicopterModel helicopter) { }

	public static ValueTuple<Single, Single> CalculateKnockoutDirection(KnockoutModel knockout, ITransformModel transform) { }

	public static float CalculateKnockoutDirectionXArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel) { }

	public static float CalculateKnockoutDirectionYArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel) { }

	public static Vector2 CalculateMoveMode(Vector2 moveModePrev, float crouch) { }

	public static Vector2 CalculateMoveModePrev(float velocity, in Vector2 currentMode, float dt) { }

	public static float CalculateMoveModeXArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel) { }

	public static float CalculateMoveModeYArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel) { }

	public static float CalculatePitchThresholdAbsForAimY(BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription) { }

	public static void CalculateRelativeVelocity(in Vector3 tickPositionDiff, in Quaternion lookRotation, float baseSpeed, float dt, out float relativeVelocity, out float relativeVelocityDirectionX, out float relativeVelocityDirectionY) { }

	public static void CalculateRelativeVelocity(ITransformModel transformModel, CharacterVelocityModel velocityModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, CharacterSpeedModel characterSpeedModel, float dt, out float relativeVelocity, out float relativeVelocityDirectionX, out float relativeVelocityDirectionY) { }

	public static float CalculateRelativeVelocityDirectionXArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel) { }

	public static float CalculateRelativeVelocityDirectionYArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel) { }

	public static float CalculateSprint(BattleCharacterConfig battleCharacterConfig, float velocity, float currentSprint, float dt) { }

	public static float CalculateSprintArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel) { }

	private static Vector2 CalculateTargetMoveMode(float velocity, in Vector2 currentMode) { }

	public static float CalculateVehicleInputXForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel) { }

	public static float CalculateVehicleInputYForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel) { }

	public static float CalculateVehicleInputZForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel) { }

}

