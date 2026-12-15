namespace Models.ReferencesProject.Descriptions.CargoExchangeWorkbench;

public class CargoExchangeWorkbenchContext
{
	public Vector3 InteractPoint; //Field offset: 0x10
	public InteractDescription InteractDescription; //Field offset: 0x20
	public CollidersDescription Colliders; //Field offset: 0x28
	public Vector3 SpawnLootPoint; //Field offset: 0x30
	public OBB[] Obbs; //Field offset: 0x40

	public CargoExchangeWorkbenchContext() { }

}

