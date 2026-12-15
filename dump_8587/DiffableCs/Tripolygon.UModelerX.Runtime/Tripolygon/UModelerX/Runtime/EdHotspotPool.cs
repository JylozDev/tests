namespace Tripolygon.UModelerX.Runtime;

public class EdHotspotPool : EdExtraPool, IExtraPoolType, IExtraPool<EdHotspot>
{
	[SerializeField]
	private EdHotspot[] faceHotspot; //Field offset: 0x30

	protected virtual int ArrayOldCapacity
	{
		 get { } //Length: 26
	}

	public EdHotspot[] FaceHotspot
	{
		 get { } //Length: 5
	}

	public EdHotspotPool() { }

	private void Add(int id, EdElemHeader header, EdHotspot faceUVParam, EdElemOffset elemOffset) { }

	public virtual void ClearDead(EdElemDeadOffsetBuffers offsetBuffers) { }

	public virtual void CloneExtraPool(EdExtraPool destPool) { }

	public virtual void CopyExtraPool(EdExtraPool destPool) { }

	internal void Deserialize(int id, int faceID, byte uvChannel) { }

	internal void Deserialize(int id, EdHotspot faceHotspot) { }

	public virtual void Empty() { }

	public override EdHotspot Get(int id) { }

	protected virtual int get_ArrayOldCapacity() { }

	public EdHotspot[] get_FaceHotspot() { }

	public override Type GetElemType() { }

	public int GetFaceID(int id) { }

	protected virtual int GetKeyID(int extraID) { }

	public override Type GetPrimaryElemPoolType() { }

	public bool GetUVChannel(int id, int uvChannel) { }

	public virtual void Join(EdExtraPool joinExtraPool, EdElemOffset elemOffset) { }

	protected virtual void OnAllocHeap(int size, bool keepData) { }

	protected virtual void OnSetKeyID(int extraID, int keyID) { }

	public virtual void OnUpdateElements(PartialPool partialPool) { }

	public virtual void RemapIDs(EdElemPoolIDMapper idMapper) { }

	public void Set(int id, EdHotspot EdHotspot) { }

	public void SetFaceID(int extraID, int faceID) { }

	public void SetUVChannel(int id, int uvChannel, bool channelEnable) { }

	public void UpdateElement(List<EdElemHeader> headers, List<EdHotspot> inFaceHotspot) { }

	public override void UpdateElement(EdElemHeader header, EdHotspot inFaceHotspot) { }

}

