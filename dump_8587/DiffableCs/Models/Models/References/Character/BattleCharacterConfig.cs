namespace Models.References.Character;

[BinarySerializable]
public class BattleCharacterConfig
{
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly PhysicsCharacterConfig <PhysicsCharacter>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly BattleCharacterSkeletonDeformationConfig <SkeletonDeformation>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <MaxHealth>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <CriticalHealth>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly TripodDescription <CameraStand>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly TripodDescription <CameraCrouch>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly float <CameraRadius>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly float <CameraRadiusCastAgainstTripodHandModifier>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private readonly long <SprintTransitionTime>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly long <SprintCooldownTime>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly float <MaxSprintAngleDot>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly long <CrouchTransitionTime>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly int <StartInventoryLinesCount>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly int <StartPocketsCount>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	private readonly CharacterSpeed <EmptyHandsCharacterSpeed>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly CharacterSpeed <CargoCharacterSpeed>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly CharacterSpeed <KnockoutCharacterSpeed>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly CharacterSpeed <SwimmingCharacterSpeed>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly float <ForwardSpeedMinCos>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly float <SideSpeedMinCos>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	private readonly float <JumpStartVelocityY>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly float <AirControlAcceleration>k__BackingField; //Field offset: 0xBC
	[CompilerGenerated]
	private readonly float <AirControlMaxVelocity>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly float <WeaponSpreadMovingSqrThreshold>k__BackingField; //Field offset: 0xC4
	[CompilerGenerated]
	private readonly float <CheatSprintModifier>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly float <BlockableShotRange>k__BackingField; //Field offset: 0xCC
	[CompilerGenerated]
	private readonly Vector3 <GrenadeThrowPositionStandOffset>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly Vector3 <GrenadeThrowPositionCrouchOffset>k__BackingField; //Field offset: 0xDC
	[CompilerGenerated]
	private readonly float <DeathFromWaterOffsetY>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly float <SprintRelativeVelocityThreshold>k__BackingField; //Field offset: 0xEC
	[CompilerGenerated]
	private readonly long <MaxTimeFallingToRegister>k__BackingField; //Field offset: 0xF0

	public float AirControlAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float AirControlMaxVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float BlockableShotRange
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public TripodDescription CameraCrouch
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	public float CameraRadius
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float CameraRadiusCastAgainstTripodHandModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public TripodDescription CameraStand
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	public CharacterSpeed CargoCharacterSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float CheatSprintModifier
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public int CriticalHealth
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long CrouchTransitionTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float DeathFromWaterOffsetY
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public CharacterSpeed EmptyHandsCharacterSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float ForwardSpeedMinCos
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public Vector3 GrenadeThrowPositionCrouchOffset
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public Vector3 GrenadeThrowPositionStandOffset
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float JumpStartVelocityY
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public CharacterSpeed KnockoutCharacterSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int MaxHealth
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float MaxSprintAngleDot
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long MaxTimeFallingToRegister
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PhysicsCharacterConfig PhysicsCharacter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float SideSpeedMinCos
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public BattleCharacterSkeletonDeformationConfig SkeletonDeformation
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long SprintCooldownTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float SprintRelativeVelocityThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public long SprintTransitionTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleCharacterStaminaConfig Stamina
	{
		 get { } //Length: 71
	}

	public int StartInventoryLinesCount
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int StartPocketsCount
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public CharacterSpeed SwimmingCharacterSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float WeaponSpreadMovingSqrThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public BattleCharacterConfig(InteractDescription interactDescription, int maxHealth, int criticalHealth, long sprintTransitionTime, long sprintCooldownTime, float maxSprintAngleDot, long crouchTransitionTime, int startInventoryLinesCount, int startPocketsCount, float forwardSpeedMinCos, float sideSpeedMinCos, CharacterSpeed emptyHandsCharacterSpeed, CharacterSpeed cargoCharacterSpeed, CharacterSpeed knockoutCharacterSpeed, float airControlAcceleration, float airControlMaxVelocity, float jumpStartVelocityY, float weaponSpreadMovingSqrThreshold, float cheatSprintModifier, TripodDescription cameraStand, TripodDescription cameraCrouch, float blockableShotRange, float cameraRadius, float cameraRadiusCastAgainstTripodHandModifier, Vector3 grenadeThrowPositionStandOffset, Vector3 grenadeThrowPositionCrouchOffset, float deathFromWaterOffsetY, float sprintRelativeVelocityThreshold, CharacterSpeed swimmingCharacterSpeed, PhysicsCharacterConfig physicsCharacter, BattleCharacterSkeletonDeformationConfig skeletonDeformation, long maxTimeFallingToRegister) { }

	[CompilerGenerated]
	public float get_AirControlAcceleration() { }

	[CompilerGenerated]
	public float get_AirControlMaxVelocity() { }

	[CompilerGenerated]
	public float get_BlockableShotRange() { }

	[CompilerGenerated]
	public TripodDescription get_CameraCrouch() { }

	[CompilerGenerated]
	public float get_CameraRadius() { }

	[CompilerGenerated]
	public float get_CameraRadiusCastAgainstTripodHandModifier() { }

	[CompilerGenerated]
	public TripodDescription get_CameraStand() { }

	[CompilerGenerated]
	public CharacterSpeed get_CargoCharacterSpeed() { }

	[CompilerGenerated]
	public float get_CheatSprintModifier() { }

	[CompilerGenerated]
	public int get_CriticalHealth() { }

	[CompilerGenerated]
	public long get_CrouchTransitionTime() { }

	[CompilerGenerated]
	public float get_DeathFromWaterOffsetY() { }

	[CompilerGenerated]
	public CharacterSpeed get_EmptyHandsCharacterSpeed() { }

	[CompilerGenerated]
	public float get_ForwardSpeedMinCos() { }

	[CompilerGenerated]
	public Vector3 get_GrenadeThrowPositionCrouchOffset() { }

	[CompilerGenerated]
	public Vector3 get_GrenadeThrowPositionStandOffset() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public float get_JumpStartVelocityY() { }

	[CompilerGenerated]
	public CharacterSpeed get_KnockoutCharacterSpeed() { }

	[CompilerGenerated]
	public int get_MaxHealth() { }

	[CompilerGenerated]
	public float get_MaxSprintAngleDot() { }

	[CompilerGenerated]
	public long get_MaxTimeFallingToRegister() { }

	[CompilerGenerated]
	public PhysicsCharacterConfig get_PhysicsCharacter() { }

	[CompilerGenerated]
	public float get_SideSpeedMinCos() { }

	[CompilerGenerated]
	public BattleCharacterSkeletonDeformationConfig get_SkeletonDeformation() { }

	[CompilerGenerated]
	public long get_SprintCooldownTime() { }

	[CompilerGenerated]
	public float get_SprintRelativeVelocityThreshold() { }

	[CompilerGenerated]
	public long get_SprintTransitionTime() { }

	public BattleCharacterStaminaConfig get_Stamina() { }

	[CompilerGenerated]
	public int get_StartInventoryLinesCount() { }

	[CompilerGenerated]
	public int get_StartPocketsCount() { }

	[CompilerGenerated]
	public CharacterSpeed get_SwimmingCharacterSpeed() { }

	[CompilerGenerated]
	public float get_WeaponSpreadMovingSqrThreshold() { }

}

