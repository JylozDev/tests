namespace UnityEngine.UIElements.UIR;

internal class DetachedAllocator : IDisposable
{
	private TempAllocator<Vertex> m_VertsPool; //Field offset: 0x10
	private TempAllocator<UInt16> m_IndexPool; //Field offset: 0x18
	private List<MeshWriteData> m_MeshWriteDataPool; //Field offset: 0x20
	private List<Int32> m_FillGradientMeshIndices; //Field offset: 0x28
	private List<FillGradient> m_FillGradients; //Field offset: 0x30
	private int m_FillGradientDataCount; //Field offset: 0x38
	private List<Int32> m_FillTextureMeshIndices; //Field offset: 0x40
	private List<Texture> m_FillTextures; //Field offset: 0x48
	private int m_FillTextureDataCount; //Field offset: 0x50
	private int m_MeshWriteDataCount; //Field offset: 0x54
	private bool m_Disposed; //Field offset: 0x58

	public DetachedAllocator() { }

	public override void Dispose() { }

	protected void Dispose(bool disposing) { }

}

