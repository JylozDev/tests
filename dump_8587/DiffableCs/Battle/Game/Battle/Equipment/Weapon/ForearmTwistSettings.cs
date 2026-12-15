namespace Game.Battle.Equipment.Weapon;

public struct ForearmTwistSettings
{
	public const float DefaultDistribution = 0,5; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private bool <Override>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <Armed>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <Aiming>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[SerializeField]
	private float <ArmedArmTwistAngle>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	[SerializeField]
	private float <AimingArmTwistAngle>k__BackingField; //Field offset: 0x10

	public private float Aiming
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float AimingArmTwistAngle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float Armed
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float ArmedArmTwistAngle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private bool Override
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 3
	}

	[CompilerGenerated]
	[IsReadOnly]
	public float get_Aiming() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_AimingArmTwistAngle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_Armed() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_ArmedArmTwistAngle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_Override() { }

	public float Resolve(float aimingWeight) { }

	public float ResolveArmTwistAngle(float aimingWeight) { }

	[CompilerGenerated]
	private void set_Aiming(float value) { }

	[CompilerGenerated]
	private void set_AimingArmTwistAngle(float value) { }

	[CompilerGenerated]
	private void set_Armed(float value) { }

	[CompilerGenerated]
	private void set_ArmedArmTwistAngle(float value) { }

	[CompilerGenerated]
	private void set_Override(bool value) { }

}

