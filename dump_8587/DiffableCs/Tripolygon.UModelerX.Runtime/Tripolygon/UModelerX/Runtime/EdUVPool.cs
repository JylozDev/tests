namespace Tripolygon.UModelerX.Runtime;

public class EdUVPool : EdElemPool
{
	[SerializeField]
	private EdUV[] edUVs; //Field offset: 0x28
	[SerializeField]
	private Vector2[] uvs; //Field offset: 0x30

	protected virtual int ArrayOldCapacity
	{
		 get { } //Length: 26
	}

	public EdUV[] EdUVs
	{
		 get { } //Length: 5
	}

	public Vector2[] UVs
	{
		 get { } //Length: 5
	}

	public EdUVPool() { }

	public void Add(int id, EdElemHeader header, EdUV rawUV, Vector2 uv, EdElemOffset elemOffset) { }

	public void ClearDead(EdElemDeadOffsetBuffers offsetBuffers) { }

	public void ClearUnusedUV(EdVertexPool vertexPool) { }

	public void ClearVertexID(int id) { }

	public void Clone(EdUVPool destPool) { }

	public void Copy(EdUVPool destPool) { }

	internal void Deserialize(int id, int vertexID, Vector2 uv) { }

	public virtual void Empty() { }

	public EdUV Get(int id) { }

	protected virtual int get_ArrayOldCapacity() { }

	public EdUV[] get_EdUVs() { }

	public Vector2[] get_UVs() { }

	public Vector2 GetUV(int id) { }

	public int GetVertexID(int id) { }

	public void Join(EdUVPool pool, EdElemOffset elemOffset) { }

	protected virtual void OnAllocHeap(int size, bool keepData) { }

	public void RemapIDs(EdElemPoolIDMapper idMapper) { }

	public void SetUV(int id, Vector2 uv) { }

	public void SetVertexID(int id, int vertexID) { }

	public void UpdateElement(List<EdElemHeader> headers, List<EdUV> inUVs, List<Vector2> inUVCoords) { }

}

