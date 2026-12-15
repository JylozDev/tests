namespace Models.References.Car;

[BinarySerializable]
public class CarInteractionPointsDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Vector3 <LocalInteractPoint>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <TrunkLocalInteractPoint>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly InteractDescription <TrunkInteractDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Vector3 <HoodLocalInteractPoint>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly InteractDescription <HoodInteractDescription>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Vector3 <UndercarriageLocalInteractPoint>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly InteractDescription <UndercarriageInteractDescription>k__BackingField; //Field offset: 0x78

	public InteractDescription HoodInteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 HoodLocalInteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 LocalInteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public InteractDescription TrunkInteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 TrunkLocalInteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public InteractDescription UndercarriageInteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 UndercarriageLocalInteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public CarInteractionPointsDescription(string id, int index, Vector3 localInteractPoint, InteractDescription interactDescription, Vector3 trunkLocalInteractPoint, InteractDescription trunkInteractDescription, Vector3 hoodLocalInteractPoint, InteractDescription hoodInteractDescription, Vector3 undercarriageLocalInteractPoint, InteractDescription undercarriageInteractDescription) { }

	[CompilerGenerated]
	public InteractDescription get_HoodInteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_HoodLocalInteractPoint() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_LocalInteractPoint() { }

	[CompilerGenerated]
	public InteractDescription get_TrunkInteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_TrunkLocalInteractPoint() { }

	[CompilerGenerated]
	public InteractDescription get_UndercarriageInteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_UndercarriageLocalInteractPoint() { }

}

