namespace Models.References.Bollard;

[BinarySerializable]
public class LocationBollardDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <KinematicObjectsControllerEntityId>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Region>k__BackingField; //Field offset: 0x28

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int KinematicObjectsControllerEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IReadOnlyList<OBB> Region
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationBollardDescription(string id, int index, int entityId, int kinematicObjectsControllerEntityId, IReadOnlyList<OBB> region) { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public int get_KinematicObjectsControllerEntityId() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Region() { }

}

