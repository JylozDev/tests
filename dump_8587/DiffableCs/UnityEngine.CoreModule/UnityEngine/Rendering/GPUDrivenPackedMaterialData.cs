namespace UnityEngine.Rendering;

[UsedByNativeCode]
internal struct GPUDrivenPackedMaterialData
{
	private uint data; //Field offset: 0x0

	public bool hasTessellation
	{
		 get { } //Length: 7
	}

	public bool isMotionVectorsPassEnabled
	{
		 get { } //Length: 7
	}

	public bool isTransparent
	{
		 get { } //Length: 6
	}

	public bool supportsCrossFade
	{
		 get { } //Length: 7
	}

	public GPUDrivenPackedMaterialData() { }

	public bool Equals(GPUDrivenPackedMaterialData other) { }

	public bool get_hasTessellation() { }

	public bool get_isMotionVectorsPassEnabled() { }

	public bool get_isTransparent() { }

	public bool get_supportsCrossFade() { }

}

