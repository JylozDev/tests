namespace UnityEngine.Rendering;

[UsedByNativeCode]
internal struct GPUDrivenMeshLodInfo
{
	public int levelCount; //Field offset: 0x0
	public float lodSlope; //Field offset: 0x4
	public float lodBias; //Field offset: 0x8

	public bool lodSelectionActive
	{
		 get { } //Length: 7
	}

	public bool get_lodSelectionActive() { }

}

