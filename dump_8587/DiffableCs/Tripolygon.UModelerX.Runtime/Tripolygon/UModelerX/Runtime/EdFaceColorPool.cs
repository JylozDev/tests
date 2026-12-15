namespace Tripolygon.UModelerX.Runtime;

public class EdFaceColorPool : EdExtraPool, IExtraPoolType, IExtraPool<EdFaceColor>
{
	[SerializeField]
	private EdFaceColor[] faceColors; //Field offset: 0x30

	protected virtual int ArrayOldCapacity
	{
		 get { } //Length: 26
	}

	public EdFaceColor[] FaceColors
	{
		 get { } //Length: 5
	}

	public EdFaceColorPool() { }

	private void Add(int id, EdElemHeader header, EdFaceColor faceColor, EdElemOffset elemOffset) { }

	public virtual void ClearDead(EdElemDeadOffsetBuffers offsetBuffers) { }

	public virtual void CloneExtraPool(EdExtraPool destPool) { }

	public virtual void CopyExtraPool(EdExtraPool destPool) { }

	internal void Deserialize(int id, int faceID, Color32 color32) { }

	public virtual void Empty() { }

	public override EdFaceColor Get(int id) { }

	protected virtual int get_ArrayOldCapacity() { }

	public EdFaceColor[] get_FaceColors() { }

	public Color32 GetColor(int id) { }

	public override Type GetElemType() { }

	public int GetFaceID(int id) { }

	protected virtual int GetKeyID(int extraID) { }

	public override Type GetPrimaryElemPoolType() { }

	public virtual void Join(EdExtraPool joinExtraPool, EdElemOffset elemOffset) { }

	protected virtual void OnAllocHeap(int size, bool keepData) { }

	protected virtual void OnSetKeyID(int extraID, int keyID) { }

	public virtual void OnUpdateElements(PartialPool partialPool) { }

	public virtual void RemapIDs(EdElemPoolIDMapper idMapper) { }

	public void SetColor(int id, Color32 color32) { }

	public void SetFaceID(int extraID, int faceID) { }

	public void UpdateElement(List<EdElemHeader> headers, List<EdFaceColor> inFaceColors) { }

	public override void UpdateElement(EdElemHeader header, EdFaceColor inFaceColor) { }

}

