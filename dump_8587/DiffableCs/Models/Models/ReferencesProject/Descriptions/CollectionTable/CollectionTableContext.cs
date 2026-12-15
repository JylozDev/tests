namespace Models.ReferencesProject.Descriptions.CollectionTable;

public class CollectionTableContext
{
	public Vector3 InteractPoint; //Field offset: 0x10
	public InteractDescription InteractDescription; //Field offset: 0x20
	public Vector3 RewardPoint; //Field offset: 0x28
	public Vector3 RewardInteractPoint; //Field offset: 0x34
	public CollidersDescription Colliders; //Field offset: 0x40
	public OBB[] Obbs; //Field offset: 0x48
	public Vector3 SpawnLootPoint; //Field offset: 0x50

	public CollectionTableContext() { }

}

