namespace Models.References.Storage;

public class PlotStorageDescription
{
	[CompilerGenerated]
	private readonly StorageSlotDescription <SlotDescription>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x24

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

	public StorageSlotDescription SlotDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotStorageDescription(StorageSlotDescription slotDescription, Vector3 position, Quaternion orientation) { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public StorageSlotDescription get_SlotDescription() { }

}

