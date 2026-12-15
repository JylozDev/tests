namespace Models.References.Vehicle;

[BinarySerializable]
public class VehicleSuspensionDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly float <SuspensionRestLength>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <SuspensionUpperLimit>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <SuspensionLowerLimit>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <SuspensionSpringStiffnessPercent>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly float <SuspensionSpringDamperCompressionPercent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <SuspensionSpringDamperReboundPercent>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly float <WheelRadius>k__BackingField; //Field offset: 0x38

	public float SuspensionLowerLimit
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SuspensionRestLength
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SuspensionSpringDamperCompressionPercent
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SuspensionSpringDamperReboundPercent
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SuspensionSpringStiffnessPercent
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SuspensionUpperLimit
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float WheelRadius
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public VehicleSuspensionDescription(string id, int index, float suspensionRestLength, float wheelRadius, float suspensionSpringStiffnessPercent, float suspensionSpringDamperCompressionPercent, float suspensionSpringDamperReboundPercent, float suspensionUpperLimit, float suspensionLowerLimit) { }

	[CompilerGenerated]
	public float get_SuspensionLowerLimit() { }

	[CompilerGenerated]
	public float get_SuspensionRestLength() { }

	[CompilerGenerated]
	public float get_SuspensionSpringDamperCompressionPercent() { }

	[CompilerGenerated]
	public float get_SuspensionSpringDamperReboundPercent() { }

	[CompilerGenerated]
	public float get_SuspensionSpringStiffnessPercent() { }

	[CompilerGenerated]
	public float get_SuspensionUpperLimit() { }

	[CompilerGenerated]
	public float get_WheelRadius() { }

}

