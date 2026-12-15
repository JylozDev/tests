namespace Models.ReferencesProject.Descriptions.CargoProductionWorkbench;

public class CargoProductionWorkbenchContext
{
	public CollidersDescription Colliders; //Field offset: 0x10
	public Vector3 InteractPoint; //Field offset: 0x18
	public InteractDescription InputInteractDescription; //Field offset: 0x28
	public Vector3[] InteractPointSlots; //Field offset: 0x30
	public Vector3 SpawnLootPoint; //Field offset: 0x38
	public OBB[] Obbs; //Field offset: 0x48

	public CargoProductionWorkbenchContext() { }

}

