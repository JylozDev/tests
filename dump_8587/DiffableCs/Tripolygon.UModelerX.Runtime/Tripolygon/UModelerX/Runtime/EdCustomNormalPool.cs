namespace Tripolygon.UModelerX.Runtime;

public class EdCustomNormalPool : EdExtraPool, IExtraPoolType, IExtraPool<EdCustomNormal>
{
	[SerializeField]
	private EdCustomNormal[] customNormals; //Field offset: 0x30

	protected virtual int ArrayOldCapacity
	{
		 get { } //Length: 26
	}

	public EdCustomNormal[] CustomNormals
	{
		 get { } //Length: 5
	}

	public EdCustomNormalPool() { }

	private void Add(int id, EdElemHeader header, EdCustomNormal faceNormal, EdElemOffset elemOffset) { }

	public virtual void ClearDead(EdElemDeadOffsetBuffers offsetBuffers) { }

	public virtual void CloneExtraPool(EdExtraPool destPool) { }

	public virtual void CopyExtraPool(EdExtraPool destPool) { }

	internal void Deserialize(int id, int loopID, Quaternion customNormal) { }

	public virtual void Empty() { }

	public override EdCustomNormal Get(int id) { }

	protected virtual int get_ArrayOldCapacity() { }

	public EdCustomNormal[] get_CustomNormals() { }

	public override Type GetElemType() { }

	protected virtual int GetKeyID(int extraID) { }

	public int GetLoopID(int id) { }

	public Quaternion GetNormalRotation(int id) { }

	public override Type GetPrimaryElemPoolType() { }

	public virtual void Join(EdExtraPool joinExtraPool, EdElemOffset elemOffset) { }

	protected virtual void OnAllocHeap(int size, bool keepData) { }

	protected virtual void OnSetKeyID(int extraID, int keyID) { }

	public virtual void OnUpdateElements(PartialPool partialPool) { }

	public virtual void RemapIDs(EdElemPoolIDMapper idMapper) { }

	public void SetLoopID(int extraID, int loopID) { }

	public void SetNormalRotation(int id, Quaternion customNormal) { }

	public void UpdateElement(List<EdElemHeader> headers, List<EdCustomNormal> inCustomNormals) { }

	public override void UpdateElement(EdElemHeader header, EdCustomNormal inCustomNormal) { }

}

