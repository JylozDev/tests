namespace Models.References.Character;

[BinarySerializable]
public class PhysicsCharacterConfig
{
	[CompilerGenerated]
	private readonly float <InvMass>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <CharacterVsCharacterRadius>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <DefaultRadius>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <StandLength>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly float <CrouchLength>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <StepHeight>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <GroundCheckRadiusVsCharacter>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <GroundCheckRadiusDefault>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly float <GroundSurfaceMinCos>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <GroundSurfaceInWaterMinCos>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly float <GroundErrorSoftCorrection>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly float <GroundErrorHardCorrection>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly float <WaterErrorCorrection>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly float <MaxDownStepHeight>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly float <LookDirectionPitchThreshold>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly float <ForwardMovementConstraintAngle>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly float <IdleBodyYawEasingSpeed>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly float <KnockedBodyYawChangeSpeed>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly float <RisingGravityMagnitude>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly float <FallingGravityMagnitude>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private readonly float <JumpFreeSpaceDistanceAbove>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly float <JumpDynamicFreeSpaceDistanceAbove>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private readonly float <MaxFallingSpeed>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly float <MinCharacterHeightAboveWaterForCrouch>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	private readonly float <MinCharacterHeightAboveWaterForKnockout>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly float <MinCharacterHeightAboveWaterForArresting>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private readonly float <EnterSwimmingStateCharacterHeightAboveWater>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly float <LeaveSwimmingStateCharacterHeightAboveWaterHysteresis>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	private readonly float <SwimmingStateCharacterHeightAboveWater>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly float <GroundedVelocityChangeMaxSpeedX>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	private readonly float <GroundedVelocityChangeMaxSpeedZ>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly float <SwimmingVelocityChangeMaxSpeedX>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	private readonly float <SwimmingVelocityChangeMaxSpeedZ>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly float <VelocityMultiplierOnGrounded>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	private readonly float <SprintYawAngularSpeedPerTick>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly float <SprintYawAngularSpeedSin>k__BackingField; //Field offset: 0x9C
	[CompilerGenerated]
	private readonly float <SprintYawAngularSpeedCos>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly byte <StuckInFallingStateCounterMaxValue>k__BackingField; //Field offset: 0xA4

	public float CharacterVsCharacterRadius
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float CrouchLength
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float DefaultRadius
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float EnterSwimmingStateCharacterHeightAboveWater
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float FallingGravityMagnitude
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float ForwardMovementConstraintAngle
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float GroundCheckRadiusDefault
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float GroundCheckRadiusVsCharacter
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float GroundedVelocityChangeMaxSpeedX
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float GroundedVelocityChangeMaxSpeedZ
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float GroundErrorHardCorrection
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float GroundErrorSoftCorrection
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float GroundSurfaceInWaterMinCos
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float GroundSurfaceMinCos
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float IdleBodyYawEasingSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float InvMass
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float JumpDynamicFreeSpaceDistanceAbove
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float JumpFreeSpaceDistanceAbove
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float KnockedBodyYawChangeSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float LeaveSwimmingStateCharacterHeightAboveWaterHysteresis
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float LookDirectionPitchThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float MaxDownStepHeight
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float MaxFallingSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float MinCharacterHeightAboveWaterForArresting
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float MinCharacterHeightAboveWaterForCrouch
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float MinCharacterHeightAboveWaterForKnockout
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float RisingGravityMagnitude
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SprintYawAngularSpeedCos
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float SprintYawAngularSpeedPerTick
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float SprintYawAngularSpeedSin
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float StandLength
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float StepHeight
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public byte StuckInFallingStateCounterMaxValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float SwimmingStateCharacterHeightAboveWater
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float SwimmingVelocityChangeMaxSpeedX
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float SwimmingVelocityChangeMaxSpeedZ
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float VelocityMultiplierOnGrounded
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float WaterErrorCorrection
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public PhysicsCharacterConfig(float invMass, float characterVsCharacterRadius, float defaultRadius, float standLength, float crouchLength, float stepHeight, float groundCheckRadiusVsCharacter, float groundCheckRadiusDefault, float groundSurfaceMinCos, float maxDownStepHeight, float lookDirectionPitchThreshold, float forwardMovementConstraintAngle, float jumpFreeSpaceDistanceAbove, float risingGravityMagnitude, float fallingGravityMagnitude, float jumpDynamicFreeSpaceDistanceAbove, float idleBodyYawEasingSpeed, float maxFallingSpeed, float knockedBodyYawChangeSpeed, float waterErrorCorrection, float minCharacterHeightAboveWaterForCrouch, float enterSwimmingStateCharacterHeightAboveWater, float leaveSwimmingStateCharacterHeightAboveWaterHysteresis, float swimmingStateCharacterHeightAboveWater, float minCharacterHeightAboveWaterForKnockout, float groundErrorSoftCorrection, float groundErrorHardCorrection, float groundSurfaceInWaterMinCos, float minCharacterHeightAboveWaterForArresting, float velocityMultiplierOnGrounded, float groundedVelocityChangeMaxSpeedX, float groundedVelocityChangeMaxSpeedZ, float swimmingVelocityChangeMaxSpeedX, float swimmingVelocityChangeMaxSpeedZ, float sprintYawAngularSpeedPerTick, byte stuckInFallingStateCounterMaxValue) { }

	[CompilerGenerated]
	public float get_CharacterVsCharacterRadius() { }

	[CompilerGenerated]
	public float get_CrouchLength() { }

	[CompilerGenerated]
	public float get_DefaultRadius() { }

	[CompilerGenerated]
	public float get_EnterSwimmingStateCharacterHeightAboveWater() { }

	[CompilerGenerated]
	public float get_FallingGravityMagnitude() { }

	[CompilerGenerated]
	public float get_ForwardMovementConstraintAngle() { }

	[CompilerGenerated]
	public float get_GroundCheckRadiusDefault() { }

	[CompilerGenerated]
	public float get_GroundCheckRadiusVsCharacter() { }

	[CompilerGenerated]
	public float get_GroundedVelocityChangeMaxSpeedX() { }

	[CompilerGenerated]
	public float get_GroundedVelocityChangeMaxSpeedZ() { }

	[CompilerGenerated]
	public float get_GroundErrorHardCorrection() { }

	[CompilerGenerated]
	public float get_GroundErrorSoftCorrection() { }

	[CompilerGenerated]
	public float get_GroundSurfaceInWaterMinCos() { }

	[CompilerGenerated]
	public float get_GroundSurfaceMinCos() { }

	[CompilerGenerated]
	public float get_IdleBodyYawEasingSpeed() { }

	[CompilerGenerated]
	public float get_InvMass() { }

	[CompilerGenerated]
	public float get_JumpDynamicFreeSpaceDistanceAbove() { }

	[CompilerGenerated]
	public float get_JumpFreeSpaceDistanceAbove() { }

	[CompilerGenerated]
	public float get_KnockedBodyYawChangeSpeed() { }

	[CompilerGenerated]
	public float get_LeaveSwimmingStateCharacterHeightAboveWaterHysteresis() { }

	[CompilerGenerated]
	public float get_LookDirectionPitchThreshold() { }

	[CompilerGenerated]
	public float get_MaxDownStepHeight() { }

	[CompilerGenerated]
	public float get_MaxFallingSpeed() { }

	[CompilerGenerated]
	public float get_MinCharacterHeightAboveWaterForArresting() { }

	[CompilerGenerated]
	public float get_MinCharacterHeightAboveWaterForCrouch() { }

	[CompilerGenerated]
	public float get_MinCharacterHeightAboveWaterForKnockout() { }

	[CompilerGenerated]
	public float get_RisingGravityMagnitude() { }

	[CompilerGenerated]
	public float get_SprintYawAngularSpeedCos() { }

	[CompilerGenerated]
	public float get_SprintYawAngularSpeedPerTick() { }

	[CompilerGenerated]
	public float get_SprintYawAngularSpeedSin() { }

	[CompilerGenerated]
	public float get_StandLength() { }

	[CompilerGenerated]
	public float get_StepHeight() { }

	[CompilerGenerated]
	public byte get_StuckInFallingStateCounterMaxValue() { }

	[CompilerGenerated]
	public float get_SwimmingStateCharacterHeightAboveWater() { }

	[CompilerGenerated]
	public float get_SwimmingVelocityChangeMaxSpeedX() { }

	[CompilerGenerated]
	public float get_SwimmingVelocityChangeMaxSpeedZ() { }

	[CompilerGenerated]
	public float get_VelocityMultiplierOnGrounded() { }

	[CompilerGenerated]
	public float get_WaterErrorCorrection() { }

}

