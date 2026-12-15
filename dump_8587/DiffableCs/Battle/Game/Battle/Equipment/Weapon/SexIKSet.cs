namespace Game.Battle.Equipment.Weapon;

public struct SexIKSet : ISerializationCallbackReceiver
{
	[SerializeField]
	private AnimationIKClip[] _shotAnimations; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private AnimationIKClip <BurstStartShotAnimation>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[SerializeField]
	private PoseIK <ArmedPose>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private PoseIK <AimingArmedPose>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private PoseIK <LeftElbowPose>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private PoseIK <AimingLeftElbowPose>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private PoseIK <LeftWristPose>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private PoseIK <AimingLeftWristPose>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private PoseIK <RightWristPose>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private PoseIK <AimingRightWristPose>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private ForearmTwistSettings <ForearmTwist>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private ShuffleContainer<AnimationIKClip> <ShotAnimations>k__BackingField; //Field offset: 0x68

	public private PoseIK AimingArmedPose
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PoseIK AimingLeftElbowPose
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PoseIK AimingLeftWristPose
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PoseIK AimingRightWristPose
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PoseIK ArmedPose
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AnimationIKClip BurstStartShotAnimation
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ForearmTwistSettings ForearmTwist
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 17
		[CompilerGenerated]
		private set { } //Length: 14
	}

	public private PoseIK LeftElbowPose
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PoseIK LeftWristPose
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PoseIK RightWristPose
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ShuffleContainer<AnimationIKClip> ShotAnimations
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public PoseIK get_AimingArmedPose() { }

	[CompilerGenerated]
	[IsReadOnly]
	public PoseIK get_AimingLeftElbowPose() { }

	[CompilerGenerated]
	[IsReadOnly]
	public PoseIK get_AimingLeftWristPose() { }

	[CompilerGenerated]
	[IsReadOnly]
	public PoseIK get_AimingRightWristPose() { }

	[CompilerGenerated]
	[IsReadOnly]
	public PoseIK get_ArmedPose() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AnimationIKClip get_BurstStartShotAnimation() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ForearmTwistSettings get_ForearmTwist() { }

	[CompilerGenerated]
	[IsReadOnly]
	public PoseIK get_LeftElbowPose() { }

	[CompilerGenerated]
	[IsReadOnly]
	public PoseIK get_LeftWristPose() { }

	[CompilerGenerated]
	[IsReadOnly]
	public PoseIK get_RightWristPose() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ShuffleContainer<AnimationIKClip> get_ShotAnimations() { }

	[CompilerGenerated]
	private void set_AimingArmedPose(PoseIK value) { }

	[CompilerGenerated]
	private void set_AimingLeftElbowPose(PoseIK value) { }

	[CompilerGenerated]
	private void set_AimingLeftWristPose(PoseIK value) { }

	[CompilerGenerated]
	private void set_AimingRightWristPose(PoseIK value) { }

	[CompilerGenerated]
	private void set_ArmedPose(PoseIK value) { }

	[CompilerGenerated]
	private void set_BurstStartShotAnimation(AnimationIKClip value) { }

	[CompilerGenerated]
	private void set_ForearmTwist(ForearmTwistSettings value) { }

	[CompilerGenerated]
	private void set_LeftElbowPose(PoseIK value) { }

	[CompilerGenerated]
	private void set_LeftWristPose(PoseIK value) { }

	[CompilerGenerated]
	private void set_RightWristPose(PoseIK value) { }

	[CompilerGenerated]
	private void set_ShotAnimations(ShuffleContainer<AnimationIKClip> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

