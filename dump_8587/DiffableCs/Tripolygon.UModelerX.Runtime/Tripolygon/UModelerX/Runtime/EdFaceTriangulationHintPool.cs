namespace Tripolygon.UModelerX.Runtime;

public class EdFaceTriangulationHintPool : EdExtraPool, IExtraPoolType, IExtraPool<EdFaceTriangulationHint>
{
	[SerializeField]
	private EdFaceTriangulationHint[] faceTriangulationHints; //Field offset: 0x30

	protected virtual int ArrayOldCapacity
	{
		 get { } //Length: 26
	}

	public EdFaceTriangulationHint[] FaceTriangulationHints
	{
		 get { } //Length: 5
	}

	public EdFaceTriangulationHintPool() { }

	private void Add(int id, EdElemHeader header, EdFaceTriangulationHint faceTriangulationHint, EdElemOffset elemOffset) { }

	public virtual void ClearDead(EdElemDeadOffsetBuffers offsetBuffers) { }

	public virtual void CloneExtraPool(EdExtraPool destPool) { }

	public virtual void CopyExtraPool(EdExtraPool destPool) { }

	internal void Deserialize(int id, EdFaceTriangulationHint faceTriangulationHint) { }

	public virtual void Empty() { }

	public List<TriangulationHint> GeFaceTriangulationHints(int extraID) { }

	public override EdFaceTriangulationHint Get(int id) { }

	protected virtual int get_ArrayOldCapacity() { }

	public EdFaceTriangulationHint[] get_FaceTriangulationHints() { }

	public override Type GetElemType() { }

	public int GetFaceID(int extraID) { }

	protected virtual int GetKeyID(int extraID) { }

	public override Type GetPrimaryElemPoolType() { }

	public virtual void Join(EdExtraPool joinExtraPool, EdElemOffset elemOffset) { }

	protected virtual void OnAllocHeap(int size, bool keepData) { }

	protected virtual void OnSetKeyID(int extraID, int keyID) { }

	public virtual void OnUpdateElements(PartialPool partialPool) { }

	public virtual void RemapIDs(EdElemPoolIDMapper idMapper) { }

	public void Set(int id, EdFaceTriangulationHint edFaceTriangulationHint) { }

	public void SetFaceID(int extraID, int faceID) { }

	public void SetFaceTriangulationHints(int id, List<TriangulationHint> faceTriangulationHints) { }

	public override void UpdateElement(EdElemHeader header, EdFaceTriangulationHint data) { }

	public void UpdateElement(List<EdElemHeader> headers, List<EdFaceTriangulationHint> inFaceTriangulationHint) { }

}

