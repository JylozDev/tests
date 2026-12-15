namespace Tripolygon.UModelerX.Runtime;

public class MirrorCache
{
	private Dictionary<Int32, Int32> inputToMirroredVertex; //Field offset: 0x10
	private Dictionary<EdUVEdgeKey, Int32> newMirrorUVs; //Field offset: 0x18
	private Dictionary<Int32, Int32> newInnerMirrorUVs; //Field offset: 0x20
	public List<Int32> mirroredFaceVertexIDs; //Field offset: 0x28
	public List<Int32> realFaceVertexIDs; //Field offset: 0x30
	public List<Int32> mirroredFaceUVIDs; //Field offset: 0x38
	public List<Int32> realFaceUVIDs; //Field offset: 0x40
	public Dictionary<Int32, Int32> inputToMirroredEdgeVertex; //Field offset: 0x48
	public List<Int32> removeFaces; //Field offset: 0x50

	public Dictionary<Int32, Int32> InputToMirroredVertex
	{
		 get { } //Length: 5
	}

	public Dictionary<Int32, Int32> NewInnerMirrorUVs
	{
		 get { } //Length: 5
	}

	public Dictionary<EdUVEdgeKey, Int32> NewMirrorUVs
	{
		 get { } //Length: 5
	}

	public MirrorCache() { }

	public void Clear() { }

	public Dictionary<Int32, Int32> get_InputToMirroredVertex() { }

	public Dictionary<Int32, Int32> get_NewInnerMirrorUVs() { }

	public Dictionary<EdUVEdgeKey, Int32> get_NewMirrorUVs() { }

}

