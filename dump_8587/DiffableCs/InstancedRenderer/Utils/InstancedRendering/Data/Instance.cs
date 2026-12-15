namespace Utils.InstancedRendering.Data;

public struct Instance : IComparable<Instance>
{
	public int ID; //Field offset: 0x0
	public float Distance; //Field offset: 0x4
	public float LODFade; //Field offset: 0x8
	public float SmoothAppearFactor; //Field offset: 0xC

	public Instance(int id, float distance, float lodFade = 1, float smoothAppearFactor = 0) { }

	public override int CompareTo(Instance other) { }

}

