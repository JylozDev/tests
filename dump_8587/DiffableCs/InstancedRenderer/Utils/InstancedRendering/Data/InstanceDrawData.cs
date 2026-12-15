namespace Utils.InstancedRendering.Data;

public struct InstanceDrawData
{
	public uint VisibleInstanceId; //Field offset: 0x0
	public float LODFade; //Field offset: 0x4
	public float SmoothAppearFactor; //Field offset: 0x8

	public InstanceDrawData(uint visibleInstanceId, float lodFade, float smoothAppearFactor) { }

	public static int Size() { }

}

