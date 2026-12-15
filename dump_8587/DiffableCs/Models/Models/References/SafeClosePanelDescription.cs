namespace Models.References;

[BinarySerializable]
public class SafeClosePanelDescription
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <DoorEntityId>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x28

	public int DoorEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public SafeClosePanelDescription(int entityId, int doorEntityId, Vector3 position, InteractDescription interactDescription) { }

	[CompilerGenerated]
	public int get_DoorEntityId() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

}

