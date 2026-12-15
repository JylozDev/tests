namespace Tripolygon.UModelerX.Runtime;

public class EdFaceUVParamPool : EdExtraPool, IExtraPoolType, IExtraPool<EdFaceUVParam>
{
	[SerializeField]
	private EdFaceUVParam[] faceUVParams; //Field offset: 0x30

	protected virtual int ArrayOldCapacity
	{
		 get { } //Length: 26
	}

	public EdFaceUVParam[] FaceUVParams
	{
		 get { } //Length: 5
	}

	public EdFaceUVParamPool() { }

	private void Add(int id, EdElemHeader header, EdFaceUVParam faceUVParam, EdElemOffset elemOffset) { }

	public virtual void ClearDead(EdElemDeadOffsetBuffers offsetBuffers) { }

	public virtual void CloneExtraPool(EdExtraPool destPool) { }

	public virtual void CopyExtraPool(EdExtraPool destPool) { }

	internal void Deserialize(int id, EdFaceUVParam faceUVParam) { }

	public virtual void Empty() { }

	public int FindChannel(int id, int uvChannel) { }

	public override EdFaceUVParam Get(int id) { }

	protected virtual int get_ArrayOldCapacity() { }

	public EdFaceUVParam[] get_FaceUVParams() { }

	public override Type GetElemType() { }

	public int GetFaceID(int id) { }

	protected virtual int GetKeyID(int extraID) { }

	public override Type GetPrimaryElemPoolType() { }

	public Nullable<FaceUVParam> GetUVParam(int id, int uvChannel) { }

	public virtual void Join(EdExtraPool joinExtraPool, EdElemOffset elemOffset) { }

	protected virtual void OnAllocHeap(int size, bool keepData) { }

	protected virtual void OnSetKeyID(int extraID, int keyID) { }

	public virtual void OnUpdateElements(PartialPool partialPool) { }

	public virtual void RemapIDs(EdElemPoolIDMapper idMapper) { }

	public void Set(int id, EdFaceUVParam edFaceUVParam) { }

	public void SetFaceID(int extraID, int faceID) { }

	public void SetUVParam(int id, FaceUVParam faceUVParam) { }

	public override void UpdateElement(EdElemHeader header, EdFaceUVParam inFaceUVParam) { }

	public void UpdateElement(List<EdElemHeader> headers, List<EdFaceUVParam> inFaceUVParam) { }

}

