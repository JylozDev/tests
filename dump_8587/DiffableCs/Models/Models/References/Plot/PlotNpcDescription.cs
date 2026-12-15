namespace Models.References.Plot;

public class PlotNpcDescription
{
	[CompilerGenerated]
	private readonly NPCDescription <NpcDescription>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly TraderInventoryDescription <TraderInventory>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x2C

	public NPCDescription NpcDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public TraderInventoryDescription TraderInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotNpcDescription(NPCDescription npcDescription, TraderInventoryDescription traderInventory, Vector3 position, Quaternion orientation) { }

	[CompilerGenerated]
	public NPCDescription get_NpcDescription() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public TraderInventoryDescription get_TraderInventory() { }

}

