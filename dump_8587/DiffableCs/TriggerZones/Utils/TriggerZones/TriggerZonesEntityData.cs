namespace Utils.TriggerZones;

public struct TriggerZonesEntityData
{
	public Action<Int32, Collider> OnTriggerEnterCallback; //Field offset: 0x0
	public Action<Int32, Collider> OnTriggerExitCallback; //Field offset: 0x8
	public Collider Collider; //Field offset: 0x10
	public Transform Transform; //Field offset: 0x18
	public Vector3 LastPosition; //Field offset: 0x20
	public Quaternion LastOrientation; //Field offset: 0x2C
	public int RegularGridId; //Field offset: 0x3C
	public int DynamicGroupId; //Field offset: 0x40
	public bool WasLogNonFiniteBounds; //Field offset: 0x44

}

