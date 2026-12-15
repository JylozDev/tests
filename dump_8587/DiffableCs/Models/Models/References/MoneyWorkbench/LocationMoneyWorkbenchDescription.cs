namespace Models.References.MoneyWorkbench;

public class LocationMoneyWorkbenchDescription
{
	[CompilerGenerated]
	private readonly MoneyWorkbenchDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly MoneyWorkbenchEntityIds <EntityIds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x48

	public MoneyWorkbenchDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MoneyWorkbenchEntityIds EntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 InteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationMoneyWorkbenchDescription(MoneyWorkbenchDescription description, MoneyWorkbenchEntityIds entityIds, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription) { }

	[CompilerGenerated]
	public MoneyWorkbenchDescription get_Description() { }

	[CompilerGenerated]
	public MoneyWorkbenchEntityIds get_EntityIds() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

}

