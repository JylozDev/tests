namespace Models.References.Helicopter;

[BinarySerializable]
public class HelicopterInteractionPointsDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Vector3 <LocalInteractPoint>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <TrunkLocalInteractPoint>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly InteractDescription <TrunkInteractDescription>k__BackingField; //Field offset: 0x48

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

	public HelicopterInteractionPointsDescription(string id, int index, Vector3 localInteractPoint, InteractDescription interactDescription, Vector3 trunkLocalInteractPoint, InteractDescription trunkInteractDescription) { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_LocalInteractPoint() { }

	[CompilerGenerated]
	public InteractDescription get_TrunkInteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_TrunkLocalInteractPoint() { }

}

