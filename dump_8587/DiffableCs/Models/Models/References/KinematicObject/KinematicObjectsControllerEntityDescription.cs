namespace Models.References.KinematicObject;

[BinarySerializable]
public class KinematicObjectsControllerEntityDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly KinematicObjectsControllerDescription <Description>k__BackingField; //Field offset: 0x28

	public KinematicObjectsControllerDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public KinematicObjectsControllerEntityDescription(string id, int index, int entityId, KinematicObjectsControllerDescription description) { }

	[CompilerGenerated]
	public KinematicObjectsControllerDescription get_Description() { }

	[CompilerGenerated]
	public int get_EntityId() { }

}

