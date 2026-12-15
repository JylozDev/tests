namespace UnityEngine.Rendering.Universal;

internal class PostProcessMaterialLibrary
{
	public readonly Material stopNaN; //Field offset: 0x10
	public readonly Material subpixelMorphologicalAntialiasing; //Field offset: 0x18
	public readonly Material gaussianDepthOfField; //Field offset: 0x20
	public readonly Material gaussianDepthOfFieldCoC; //Field offset: 0x28
	public readonly Material bokehDepthOfField; //Field offset: 0x30
	public readonly Material bokehDepthOfFieldCoC; //Field offset: 0x38
	public readonly Material temporalAntialiasing; //Field offset: 0x40
	public readonly Material motionBlur; //Field offset: 0x48
	public readonly Material paniniProjection; //Field offset: 0x50
	public readonly Material bloom; //Field offset: 0x58
	public readonly Material[] bloomUpsample; //Field offset: 0x60
	public readonly Material lensFlareScreenSpace; //Field offset: 0x68
	public readonly Material lensFlareDataDriven; //Field offset: 0x70
	public readonly Material uber; //Field offset: 0x78
	public readonly Material scalingSetup; //Field offset: 0x80
	public readonly Material easu; //Field offset: 0x88
	public readonly Material finalPass; //Field offset: 0x90
	internal PostProcessData m_Resources; //Field offset: 0x98

	public PostProcessData resources
	{
		 get { } //Length: 8
	}

	public PostProcessMaterialLibrary(PostProcessData data) { }

	internal void Cleanup() { }

	public PostProcessData get_resources() { }

	private Material Load(Shader shader) { }

}

