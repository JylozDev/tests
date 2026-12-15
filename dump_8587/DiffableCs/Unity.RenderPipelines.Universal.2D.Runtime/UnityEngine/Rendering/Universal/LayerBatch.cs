namespace UnityEngine.Rendering.Universal;

internal struct LayerBatch
{
	public int startLayerID; //Field offset: 0x0
	public int endLayerValue; //Field offset: 0x4
	public SortingLayerRange layerRange; //Field offset: 0x8
	public LightStats lightStats; //Field offset: 0xC
	public bool useNormals; //Field offset: 0x2C
	public List<Light2D> lights; //Field offset: 0x30
	public List<Int32> shadowIndices; //Field offset: 0x38
	public List<ShadowCasterGroup2D> shadowCasters; //Field offset: 0x40
	internal Int32[] activeBlendStylesIndices; //Field offset: 0x48

	public void InitRTIds(int index) { }

}

