namespace Tripolygon.UModelerX.Runtime;

public class EdFacePool : EdElemPool
{
	public const int stereoTriangles = 6; //Field offset: 0x0
	public const int NotUnwrapped = -1; //Field offset: 0x0
	public const int SmoothingGroupMax = 32; //Field offset: 0x0
	[SerializeField]
	private EdFace[] faces; //Field offset: 0x28
	private HashSet<Int32>[] smoothingGroupList; //Field offset: 0x30

	protected virtual int ArrayOldCapacity
	{
		 get { } //Length: 26
	}

	public EdFace[] Faces
	{
		 get { } //Length: 5
	}

	public EdFacePool() { }

	public void Add(int id, EdElemHeader header, EdFace face, EdElemOffset elemOffset, int materialID) { }

	public void ClearDead(EdElemDeadOffsetBuffers offsetBuffers) { }

	public void Clone(EdFacePool destPool) { }

	public void Copy(EdFacePool destPool) { }

	internal void Deserialize(int id, int entryLoop, int entryHole, EEdRenderableFlag renderableFlag, int smoothingMask, int matID) { }

	public virtual void Empty() { }

	public EdFace Get(int id) { }

	protected virtual int get_ArrayOldCapacity() { }

	public EdFace[] get_Faces() { }

	private int GetEmptyMask(int layerMask) { }

	public int GetEntryHoleID(int id) { }

	public int GetEntryLoopID(int id) { }

	public int GetMatID(int id) { }

	public EdFace GetRef(int id) { }

	public HashSet<Int32> GetSmoothingGroupFaces(int smoothingGroupID) { }

	public int GetSmoothingMask(int id) { }

	public byte GetUnwrapChannel(int id) { }

	[Obsolete("멀티UV 이전 코드")]
	public bool GetUnwrapFlag(int id) { }

	public bool GetUnwrappedChannel(int id, int uvChannelIndex) { }

	public bool IsSmoothingGroup(int id, int layerIndex) { }

	public void Join(EdFacePool pool, EdElemOffset elemOffset, Dictionary<Int32, Int32> materialOffset) { }

	private int LayerIndexToMask(int layerIndex) { }

	public void MarkSmoothingGroup(int id, int layerIndex) { }

	public virtual void OnAfterDeserialize() { }

	protected virtual void OnAllocHeap(int size, bool keepData) { }

	public void RemapIDs(EdElemPoolIDMapper idMapper) { }

	public Dictionary<Int32, Int32> RemapMatIDs(Dictionary<Int32, Int32> remapperIDs) { }

	public void SetEntryHoleID(int id, int entryHoleID) { }

	public void SetEntryLoopID(int id, int entryLoopID) { }

	public void SetFaceSmoothingGroup() { }

	public void SetMatID(int id, int matID) { }

	public void SetSmoothingGroup(int id, int smoothingMask) { }

	public void SetSmoothingGroupFacesList(ref List<List`1<Int32>>& smoothingGroup, ref List<HashSet`1<Int32>>& notSmoothingFaces) { }

	public void SetUnwrapChannel(int id, byte unwrappdChannel) { }

	public void SetUnwrapChannel(int id, bool unwrapped, int uvChannelIndex) { }

	public void SetUnwrapFlag(int id, bool bUnwrap) { }

	public void UnmarkSmoothingGroup(int id, int layerIndex) { }

	public void UpdateElement(EdMesh edMesh, List<EdElemHeader> headers, List<EdFace> inFaces) { }

	public void UpdateSmoothingGroup(int faceID) { }

	public void UpdateSmoothingGroupAll() { }

	private void UpdateUnwrapped(EdMesh mesh, int id, int uvChannel, byte channelAdd) { }

	public void UpdateUnwrappedChannel(EdMesh mesh, List<Int32> faceIDs) { }

	public void UpdateUnwrappedChannel(EdMesh mesh, int faceID) { }

	public void UpdateUnwrappedChannel(EdMesh mesh) { }

	public void UpdateUnwrappedChannel(EdMesh mesh, Int32[] faceIDs) { }

	private void UpdateUnwrappedUV0(EdMesh mesh, int id) { }

	public bool UpdateUVChecker(EdMesh edMesh) { }

}

