namespace Models.References.Character;

[BinarySerializable]
public class BattleCharacterSkeletonDeformationConfig
{
	[CompilerGenerated]
	private readonly float <LookBottomThreshold>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <LookTopThreshold>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly Vector3 <BattleStanceWalkRotationMods>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <BattleStanceCrouchRotationMods>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Vector3 <ArmedWalkRotationMods>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <ArmedCrouchRotationMods>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly Vector3 <BoxingWalkRotationMods>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Vector3 <ThrowingWalkRotationMods>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly Vector3 <ThrowingCrouchRotationMods>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly float <ArmedWeaponDeformationChangeSpeed>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	private readonly float <HeadNeckDeformationChangeSpeed>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly float <YawDeformationChangeSpeed>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private readonly float <RollPitchDeformationChangeSpeed>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly float <NeckWeight>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	private readonly float <HeadWeight>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly float <HeadMovingWeight>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	private readonly Vector3 <NeckForward>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly Vector3 <HeadForward>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	private readonly float <HeadRotationMinAngle>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly long <ArmedAndBattleStanceDuration>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly float <TurnAngle>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly float <TurnThreshold>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	private readonly long <TurnDuration>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly float <BoxingYawOffset>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly long <TimeFallingToTreatAnimatorStateAsFalling>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly long <TimeFallingToTreatAnimatorStateAsFallingFromHeight>k__BackingField; //Field offset: 0xD0

	public long ArmedAndBattleStanceDuration
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Vector3 ArmedCrouchRotationMods
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 ArmedWalkRotationMods
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public float ArmedWeaponDeformationChangeSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public Vector3 BattleStanceCrouchRotationMods
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 BattleStanceWalkRotationMods
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 BoxingWalkRotationMods
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public float BoxingYawOffset
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public Vector3 HeadForward
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public float HeadMovingWeight
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float HeadNeckDeformationChangeSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float HeadRotationMinAngle
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float HeadWeight
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float LookBottomThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float LookTopThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public Vector3 NeckForward
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public float NeckWeight
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float RollPitchDeformationChangeSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public Vector3 ThrowingCrouchRotationMods
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 ThrowingWalkRotationMods
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public long TimeFallingToTreatAnimatorStateAsFalling
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public long TimeFallingToTreatAnimatorStateAsFallingFromHeight
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float TurnAngle
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public long TurnDuration
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float TurnThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	public float YawDeformationChangeSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public BattleCharacterSkeletonDeformationConfig(float lookBottomThreshold, float lookTopThreshold, float neckWeight, float headWeight, Vector3 neckForward, Vector3 headForward, Vector3 battleStanceWalkRotationMods, Vector3 battleStanceCrouchRotationMods, Vector3 armedWalkRotationMods, Vector3 armedCrouchRotationMods, long armedAndBattleStanceDuration, float headRotationMinAngle, float turnAngle, long turnDuration, float turnThreshold, float headMovingWeight, Vector3 boxingWalkRotationMods, float boxingYawOffset, Vector3 throwingWalkRotationMods, Vector3 throwingCrouchRotationMods, float armedWeaponDeformationChangeSpeed, float headNeckDeformationChangeSpeed, float yawDeformationChangeSpeed, float rollPitchDeformationChangeSpeed, long timeFallingToTreatAnimatorStateAsFalling, long timeFallingToTreatAnimatorStateAsFallingFromHeight) { }

	[CompilerGenerated]
	public long get_ArmedAndBattleStanceDuration() { }

	[CompilerGenerated]
	public Vector3 get_ArmedCrouchRotationMods() { }

	[CompilerGenerated]
	public Vector3 get_ArmedWalkRotationMods() { }

	[CompilerGenerated]
	public float get_ArmedWeaponDeformationChangeSpeed() { }

	[CompilerGenerated]
	public Vector3 get_BattleStanceCrouchRotationMods() { }

	[CompilerGenerated]
	public Vector3 get_BattleStanceWalkRotationMods() { }

	[CompilerGenerated]
	public Vector3 get_BoxingWalkRotationMods() { }

	[CompilerGenerated]
	public float get_BoxingYawOffset() { }

	[CompilerGenerated]
	public Vector3 get_HeadForward() { }

	[CompilerGenerated]
	public float get_HeadMovingWeight() { }

	[CompilerGenerated]
	public float get_HeadNeckDeformationChangeSpeed() { }

	[CompilerGenerated]
	public float get_HeadRotationMinAngle() { }

	[CompilerGenerated]
	public float get_HeadWeight() { }

	[CompilerGenerated]
	public float get_LookBottomThreshold() { }

	[CompilerGenerated]
	public float get_LookTopThreshold() { }

	[CompilerGenerated]
	public Vector3 get_NeckForward() { }

	[CompilerGenerated]
	public float get_NeckWeight() { }

	[CompilerGenerated]
	public float get_RollPitchDeformationChangeSpeed() { }

	[CompilerGenerated]
	public Vector3 get_ThrowingCrouchRotationMods() { }

	[CompilerGenerated]
	public Vector3 get_ThrowingWalkRotationMods() { }

	[CompilerGenerated]
	public long get_TimeFallingToTreatAnimatorStateAsFalling() { }

	[CompilerGenerated]
	public long get_TimeFallingToTreatAnimatorStateAsFallingFromHeight() { }

	[CompilerGenerated]
	public float get_TurnAngle() { }

	[CompilerGenerated]
	public long get_TurnDuration() { }

	[CompilerGenerated]
	public float get_TurnThreshold() { }

	[CompilerGenerated]
	public float get_YawDeformationChangeSpeed() { }

}

