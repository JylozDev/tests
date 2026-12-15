namespace Tripolygon.UModelerX.Runtime;

public class EdFaceHolePool : EdElemPool
{
	[SerializeField]
	private EdFaceHole[] faceHoles; //Field offset: 0x28

	protected virtual int ArrayOldCapacity
	{
		 get { } //Length: 26
	}

	public EdFaceHole[] FaceHoles
	{
		 get { } //Length: 5
	}

	public EdFaceHolePool() { }

	private void Add(int id, EdElemHeader header, EdFaceHole faceHole, EdElemOffset elemOffset) { }

	public void ClearDead(EdElemDeadOffsetBuffers offsetBuffers) { }

	public void Clone(EdFaceHolePool destPool) { }

	public void Copy(EdFaceHolePool destPool) { }

	public void Deserialize(int id, int faceID, int entryLoopID, int nextHoleID, int prevHoleID) { }

	public virtual void Empty() { }

	public EdFaceHole Get(int id) { }

	protected virtual int get_ArrayOldCapacity() { }

	public EdFaceHole[] get_FaceHoles() { }

	public int GetEntryLoopID(int id) { }

	public int GetFaceID(int id) { }

	public int GetNextHoleID(int id) { }

	public int GetPrevHoleID(int id) { }

	public EdFaceHole GetRef(int id) { }

	public void Join(EdFaceHolePool pool, EdElemOffset elemOffset) { }

	protected virtual void OnAllocHeap(int size, bool keepData) { }

	public void RemapIDs(EdElemPoolIDMapper idMapper) { }

	public void SetEntryLoopID(int id, int entryLoopID) { }

	public void SetFaceID(int id, int faceID) { }

	public void SetNextHoleID(int id, int holeID) { }

	public void SetPrevHoleID(int id, int holeID) { }

	public void UpdateElement(List<EdElemHeader> headers, List<EdFaceHole> inFaceHole) { }

}

