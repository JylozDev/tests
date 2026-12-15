namespace Utils.InstancedRendering.Data;

public class InstancesPerPrototype
{
	[HideInInspector]
	public Vector3[] Positions; //Field offset: 0x10
	[HideInInspector]
	public Quaternion[] Rotations; //Field offset: 0x18
	[HideInInspector]
	public Single[] Scales; //Field offset: 0x20
	[HideInInspector]
	public Color32[] Colors; //Field offset: 0x28
	public int InstancesCount; //Field offset: 0x30
	public int2[] DistanceToMaxInstancesVisibleInRuntime; //Field offset: 0x38

	public InstancesPerPrototype() { }

}

