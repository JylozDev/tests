namespace Tripolygon.UModelerX.Runtime;

public class EdEdgeFlagPool : EdExtraPool, IExtraPoolType, IExtraPool<EdEdgeFlag>
{
	[SerializeField]
	private EdEdgeFlag[] edgeFlags; //Field offset: 0x30

	protected virtual int ArrayOldCapacity
	{
		 get { } //Length: 26
	}

	public EdEdgeFlag[] EdgeFlags
	{
		 get { } //Length: 5
	}

	public EdEdgeFlagPool() { }

	private void Add(int id, EdElemHeader header, EdEdgeFlag edgeSeam, EdElemOffset elemOffset) { }

	public bool CheckFlag(int id, EdgeFlag flag) { }

	public virtual void ClearDead(EdElemDeadOffsetBuffers offsetBuffers) { }

	public virtual void CloneExtraPool(EdExtraPool destPool) { }

	public virtual void CopyExtraPool(EdExtraPool destPool) { }

	internal void Deserialize(int id, int edgeID, EdgeFlag edgeSeamFlag) { }

	public virtual void Empty() { }

	public override EdEdgeFlag Get(int id) { }

	protected virtual int get_ArrayOldCapacity() { }

	public EdEdgeFlag[] get_EdgeFlags() { }

	public int GetEdgeID(int id) { }

	public override Type GetElemType() { }

	public EdgeFlag GetFlag(int id) { }

	protected virtual int GetKeyID(int extraID) { }

	public override Type GetPrimaryElemPoolType() { }

	public virtual void Join(EdExtraPool joinExtraPool, EdElemOffset elemOffset) { }

	public void MarkFlag(int id, EdgeFlag flag) { }

	protected virtual void OnAllocHeap(int size, bool keepData) { }

	protected virtual void OnSetKeyID(int extraID, int keyID) { }

	public virtual void OnUpdateElements(PartialPool partialPool) { }

	public virtual void RemapIDs(EdElemPoolIDMapper idMapper) { }

	public void SetEdgeID(int extraID, int edgeID) { }

	public void SetFlag(int id, EdgeFlag flag) { }

	public void UnmarkFlag(int id, EdgeFlag flag) { }

	public override void UpdateElement(EdElemHeader header, EdEdgeFlag data) { }

	public void UpdateElement(List<EdElemHeader> headers, List<EdEdgeFlag> data) { }

}

