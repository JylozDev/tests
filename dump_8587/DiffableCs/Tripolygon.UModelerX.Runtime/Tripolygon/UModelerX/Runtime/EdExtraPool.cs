namespace Tripolygon.UModelerX.Runtime;

public abstract class EdExtraPool : EdElemPool
{
	protected Dictionary<Int32, Int32> indexCache; //Field offset: 0x28

	public Dictionary<Int32, Int32> IndexCache
	{
		 get { } //Length: 5
	}

	public bool IsEnabled
	{
		 get { } //Length: 74
	}

	protected EdExtraPool() { }

	public override void AddEdge(int edgeID, EdMesh edMesh) { }

	public override void AddFace(int faceID, EdMesh edMesh) { }

	public override void AddFaceHole(int faceHoleID, EdMesh edMesh) { }

	public override void AddLoop(int loopID, EdMesh edMesh) { }

	public override void AddUV(int uvID, EdMesh edMesh) { }

	public override void AddVertex(int vertexID, EdMesh edMesh) { }

	public void Clear() { }

	public override void ClearDead(EdElemDeadOffsetBuffers offsetBuffers) { }

	public override void CloneExtraPool(EdExtraPool expandablePool) { }

	public override void CopyExtraPool(EdExtraPool expandablePool) { }

	public virtual void Empty() { }

	protected virtual void Finalize() { }

	public Dictionary<Int32, Int32> get_IndexCache() { }

	public bool get_IsEnabled() { }

	public int GetExtraID(int keyID) { }

	protected abstract int GetKeyID(int extraID) { }

	public abstract void Join(EdExtraPool joinExtraPool, EdElemOffset elemOffset) { }

	public void KillByKeyID(int keyID) { }

	public void KillExtraID(int extraID) { }

	public virtual void OnAfterDeserialize() { }

	protected abstract void OnSetKeyID(int extraID, int keyID) { }

	public override void OnUpdateElements(PartialPool partialPool) { }

	public abstract void RemapIDs(EdElemPoolIDMapper idMapper) { }

	protected void SetKeyID(int extraID, int keyID) { }

	public bool TryExtraID(int keyID, out int extraID) { }

	public void UpdateElementsPartialPool(PartialPool partialPool) { }

	public void UpdateIndexCache() { }

}

