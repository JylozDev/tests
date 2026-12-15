namespace Tripolygon.UModelerX.Runtime;

public class EdLoopPool : EdElemPool
{
	internal class EdLoopMultiUVChannels
	{
		internal class EdLoopMultiUVs
		{
			public bool Enabled; //Field offset: 0x10
			public Int32[] MultiUVID; //Field offset: 0x18

			public EdLoopMultiUVs() { }

			internal void AllocArray(int arraySize, bool keepData) { }

			public void Clear() { }

			public void ClearDead(int id, int offsetedID, EdElemDeadOffsetBuffers offsetBuffers) { }

			public void Clone(EdLoopMultiUVs dest) { }

			public void Copy(EdLoopMultiUVs dest) { }

			public bool GetMultiUVEnabled() { }

			public void Set(int newID, int newUVID) { }

			internal void SetMultiUVEnable(int arraySize, bool isEnable) { }

		}

		[SerializeField]
		public EdLoopMultiUVs[] multiUVs; //Field offset: 0x10
		private Int32[][] multiUVID; //Field offset: 0x18

		public EdLoopMultiUVChannels() { }

		internal void Add(int loopID, EdLoopMultiUVChannels multiUVChannels, EdElemOffset offsetBuffers) { }

		internal void AllocArray(int size, bool keepData) { }

		internal void Clear() { }

		internal void ClearDead(int id, int offsetedID, EdElemDeadOffsetBuffers offsetBuffers) { }

		public EdLoopMultiUVChannels Clone() { }

		public void Copy(EdLoopMultiUVChannels destMultiUVChannels, int arraySize) { }

		internal bool GetMultiUVEnabled(int uvChannel) { }

		internal void SetMultiUVEnable(int uvChannel, int arraySize, bool isEnable) { }

		public Int32[][] UpdateMultiUVID() { }

	}

	public const int DefaultUVChannel = 0; //Field offset: 0x0
	public const int StartMultiUVChannel = 1; //Field offset: 0x0
	public const int MaxUVChannel = 8; //Field offset: 0x0
	public const byte ChannelChecker = 1; //Field offset: 0x0
	[SerializeField]
	private EdLoop[] loops; //Field offset: 0x28
	[SerializeField]
	public EdLoopMultiUVChannels MultiUVChannelUVIDs; //Field offset: 0x30
	[SerializeField]
	private EdLoopNormal[] loopNormals; //Field offset: 0x38
	public Int32[][] multiUVs; //Field offset: 0x40

	protected virtual int ArrayOldCapacity
	{
		 get { } //Length: 26
	}

	public EdLoopNormal[] LoopNormals
	{
		 get { } //Length: 5
	}

	public EdLoop[] Loops
	{
		 get { } //Length: 5
	}

	public Int32[][] MultiUVs
	{
		 get { } //Length: 63
	}

	public EdLoopPool() { }

	public void Add(int id, EdElemHeader header, EdLoop loop, EdLoopNormal loopNormal, EdLoopMultiUVChannels multiUVChannels, EdElemOffset elemOffset) { }

	public void ClearDead(EdElemDeadOffsetBuffers offsetBuffers) { }

	public void ClearMultiChannelUV(int id) { }

	public void Clone(EdLoopPool destPool) { }

	public bool ContainUV(int id, int uvID) { }

	public void Copy(EdLoopPool destPool) { }

	internal void Deserialize(int id, int vertexID, int edgeID, int faceID, int uvID, int faceHoleID, int radialPrevID, int radialNextID, int loopPrevID, int loopNextID) { }

	public virtual void Empty() { }

	public EdLoop Get(int id) { }

	protected virtual int get_ArrayOldCapacity() { }

	public EdLoopNormal[] get_LoopNormals() { }

	public EdLoop[] get_Loops() { }

	public Int32[][] get_MultiUVs() { }

	public int GetEdgeID(int id) { }

	public int GetFaceHoleID(int id) { }

	public int GetFaceID(int id) { }

	public int GetLoopNextID(int id) { }

	public EdLoopNormal GetLoopNormal(int id) { }

	public bool GetLoopNormalEnable(int id) { }

	public Quaternion GetLoopNormalRotation(int id) { }

	public int GetLoopPrevID(int id) { }

	public int GetMultiUVChannelUVID(int id, int uvChannel) { }

	public bool GetMultiUVEnabled(int uvChannel) { }

	public List<Int32> GetMultiUVEnabledList() { }

	public EdLoopNormal GetNormal(int id) { }

	public Vector3 GetPlaneNormal(EdMesh edMesh, int loopID) { }

	public int GetRadialNextID(int id) { }

	public int GetRadialPrevID(int id) { }

	public EdLoop GetRef(int id) { }

	[Obsolete("멀티UV 이전 코드")]
	public int GetUVID(int id) { }

	public int GetVertexID(int id) { }

	public void Join(EdLoopPool pool, EdElemOffset elemOffset) { }

	protected virtual void OnAllocHeap(int size, bool keepData) { }

	public void RemapIDs(EdElemPoolIDMapper idMapper) { }

	public void SetEdgeID(int id, int edgeID) { }

	public void SetFaceHoleID(int id, int faceHoleID) { }

	public void SetFaceID(int id, int faceID) { }

	public void SetLoopNextID(int id, int nextID) { }

	public void SetLoopNormal(int id, Quaternion normalRotate) { }

	public void SetLoopNormal(int id, EdLoopNormal loopNormal) { }

	public void SetLoopNormalEnable(int id, bool enable) { }

	public void SetLoopPrevID(int id, int prevID) { }

	public void SetMultiUVChannelUVID(int id, int uvID, int uvChannel) { }

	public void SetMultiUVEnable(int uvChannel, bool isEnable) { }

	public void SetMultiUVEnableList(List<Int32> uvChannelList) { }

	public void SetPlaneNormal(EdMesh edMesh, int loopID, Vector3 tranlateNormal) { }

	public void SetRadialNextID(int id, int radialNextID) { }

	public void SetRadialPrevID(int id, int radialPrevID) { }

	[Obsolete("멀티UV 이전 코드")]
	public void SetUVID(int id, int uvID) { }

	public void SetVertexID(int id, int vertexID) { }

	public void UpdateElement(List<EdElemHeader> headers, List<EdLoop> inLoops, List<EdLoopNormal> inLoopNormals, List<Int32>[] multiChannelUVIDs) { }

}

