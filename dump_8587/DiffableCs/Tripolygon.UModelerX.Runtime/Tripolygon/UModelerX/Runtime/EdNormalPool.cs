namespace Tripolygon.UModelerX.Runtime;

public class EdNormalPool : EdElemPool
{
	[SerializeField]
	private EdNormal[] edNormals; //Field offset: 0x28
	[SerializeField]
	private Quaternion[] normals; //Field offset: 0x30
	private Dictionary<Int32, Int32> cacheLoopIndices; //Field offset: 0x38

	protected virtual int ArrayOldCapacity
	{
		 get { } //Length: 26
	}

	public EdNormal[] EdNormals
	{
		 get { } //Length: 5
	}

	public Quaternion[] Normals
	{
		 get { } //Length: 5
	}

	public EdNormalPool() { }

	public void Add(int id, EdElemHeader header, EdNormal rawNormal, Quaternion uv, EdElemOffset elemOffset) { }

	public void ClearDead(EdElemDeadOffsetBuffers offsetBuffers) { }

	public void Clone(EdNormalPool destPool) { }

	public virtual void Empty() { }

	public EdNormal Get(int id) { }

	protected virtual int get_ArrayOldCapacity() { }

	public EdNormal[] get_EdNormals() { }

	public Quaternion[] get_Normals() { }

	public int GetLoopID(int id) { }

	public Quaternion GetNormal(int id) { }

	public void Join(EdNormalPool pool, EdElemOffset elemOffset) { }

	protected virtual void OnAllocHeap(int size, bool keepData) { }

	public void RemapIDs(EdElemPoolIDMapper idMapper) { }

	public void SetLoopID(int id, int loopID) { }

	public void SetNormal(int id, Quaternion uv) { }

	public void UpdateElement(List<EdElemHeader> headers, List<EdNormal> inNormals, Quaternion uv) { }

}

