namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructureTexturePaintData : ScriptableObject
{
	public int materialIndex; //Field offset: 0x18
	public Material m_Material; //Field offset: 0x20
	public int resolution; //Field offset: 0x28
	public int selectedChannel; //Field offset: 0x2C
	public List<DataStructureTexturePaintChannel> m_Channel; //Field offset: 0x30
	public List<DataStructureTextureBakeData> m_BakeTexture; //Field offset: 0x38
	public List<DataStructureTexturePaintOutput> m_Output; //Field offset: 0x40
	public List<DataStructureTexturePaintLayer> m_Layer; //Field offset: 0x48
	public Int32[] m_LayerOrder; //Field offset: 0x50

	public DataStructureTexturePaintData() { }

	internal void Deserialize(TexturePaintData loadPaintData) { }

}

