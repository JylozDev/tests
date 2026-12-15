namespace Models.ReferencesProject.Descriptions.Storage;

public class StorageBoxContext
{
	public Vector3 InteractPoint; //Field offset: 0x10
	public InteractDescription InteractDescription; //Field offset: 0x20
	public CollidersDescription Colliders; //Field offset: 0x28
	public OBB[] Obbs; //Field offset: 0x30
	public Vector3 SpawnLootPoint; //Field offset: 0x38

	public StorageBoxContext() { }

}

