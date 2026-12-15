namespace Tripolygon.UModelerX.Runtime;

public struct EdUVHelper
{
	private readonly EdMesh edMesh; //Field offset: 0x0
	private readonly int uvID; //Field offset: 0x8

	public bool IsAlive
	{
		 get { } //Length: 81
	}

	public Vector2 UV
	{
		 get { } //Length: 44
		 set { } //Length: 47
	}

	public int UVChannel
	{
		 get { } //Length: 44
		 set { } //Length: 47
	}

	public int VertexID
	{
		 get { } //Length: 44
		 set { } //Length: 47
	}

	public EdUVHelper(EdMesh inEdMesh, int inUVID) { }

	public void AddAllAdjacentUVIDs(ref HashSet<Int32>& loopIDs) { }

	public void AddAllLoopIDs(ref HashSet<Int32>& loopIDs, int uvChannel) { }

	public void AddAllPrevUVLoopIDs(ref HashSet<Int32>& loopIDs) { }

	public int CountLoops(int uvChannel) { }

	public void FindAllLoopIDs(out HashSet<Int32>& outloopIDs, int uvChannel) { }

	public bool get_IsAlive() { }

	public Vector2 get_UV() { }

	public int get_UVChannel() { }

	public int get_VertexID() { }

	public EdMesh GetEdMesh() { }

	public int GetID() { }

	public EdUV GetUV() { }

	public int GetUVChannel() { }

	public int IslandID() { }

	public bool IsMaterialChannelFilter(int materialIndex, int uvChannel) { }

	public void set_UV(Vector2 value) { }

	public void set_UVChannel(int value) { }

	public void set_VertexID(int value) { }

	public virtual string ToString() { }

}

