namespace Tripolygon.UModelerX.Runtime;

public class EdEdgePool : EdElemPool
{
	[SerializeField]
	private EdEdge[] edges; //Field offset: 0x28

	protected virtual int ArrayOldCapacity
	{
		 get { } //Length: 26
	}

	public EdEdge[] Edges
	{
		 get { } //Length: 5
	}

	public EdEdgePool() { }

	public void Add(int id, EdElemHeader header, EdEdge edge, EdElemOffset elemOffset) { }

	public bool CheckRenderableFlag(int id, EEdRenderableFlag flag) { }

	public void ClearDead(EdElemDeadOffsetBuffers offsetBuffers) { }

	public void Clone(EdEdgePool destPool) { }

	public void Copy(EdEdgePool destPool) { }

	internal void Deserialize(int id, int v0, int v1, int loop, int v0DLPrevEdge, int v0DLNextEdge, int v1DLPrevEdge, int v1DLNextEdge, EEdRenderableFlag eEdRenderableFlag) { }

	public virtual void Empty() { }

	public EdEdge Get(int id) { }

	protected virtual int get_ArrayOldCapacity() { }

	public EdEdge[] get_Edges() { }

	public int GetLoopID(int id) { }

	public EdEdge GetRef(int id) { }

	public EEdRenderableFlag GetRenderableFlags(int id) { }

	public int GetV0DLNextEdgeID(int id) { }

	public int GetV0DLPrevEdgeID(int id) { }

	public int GetV0ID(int id) { }

	public int GetV1DLNextEdgeID(int id) { }

	public int GetV1DLPrevEdgeID(int id) { }

	public int GetV1ID(int id) { }

	public bool IsUVSeam() { }

	public void Join(EdEdgePool pool, EdElemOffset elemOffset) { }

	protected virtual void OnAllocHeap(int size, bool keepData) { }

	public void RemapIDs(EdElemPoolIDMapper idMapper) { }

	public void SetLoopID(int id, int loopID) { }

	public void SetV0DLNextEdgeID(int id, int v0DLNextEdgeID) { }

	public void SetV0DLPrevEdgeID(int id, int v0DLPrevEdgeID) { }

	public void SetV0ID(int id, int v0ID) { }

	public void SetV1DLNextEdgeID(int id, int v1DLNextEdgeID) { }

	public void SetV1DLPrevEdgeID(int id, int v1DLPrevEdgeID) { }

	public void SetV1ID(int id, int v1ID) { }

	public void UpdateElement(List<EdElemHeader> headers, List<EdEdge> inEdges) { }

}

