namespace Tripolygon.UModelerX.Runtime;

public class EdVertexPool : EdElemPool
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Single, <>f__AnonymousType0`2<Int32, Single>> <>9__51_0; //Field offset: 0x8
		public static Func<<>f__AnonymousType0`2<Int32, Single>, Int32> <>9__51_1; //Field offset: 0x10
		public static Func<<>f__AnonymousType0`2<Int32, Single>, Single> <>9__51_2; //Field offset: 0x18
		public static Func<KeyValuePair`2<Int32, Single>, Single> <>9__51_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal <>f__AnonymousType0<Int32, Single> <SetBoneWeight>b__51_0(int a, float b) { }

		internal int <SetBoneWeight>b__51_1(<>f__AnonymousType0<Int32, Single> a) { }

		internal float <SetBoneWeight>b__51_2(<>f__AnonymousType0<Int32, Single> a) { }

		internal float <SetBoneWeight>b__51_3(KeyValuePair<Int32, Single> a) { }

	}

	public const int NonIndex = -1; //Field offset: 0x0
	public static BoneWeight defaultBoneWeight; //Field offset: 0x0
	[SerializeField]
	private EdVertex[] vertices; //Field offset: 0x28
	[SerializeField]
	private Vector3[] positions; //Field offset: 0x30
	[SerializeField]
	private Color[] colors; //Field offset: 0x38
	[SerializeField]
	private BoneWeight[] boneWeights; //Field offset: 0x40
	[SerializeField]
	private EActivateBuffer activateBuffer; //Field offset: 0x48
	public int boneIndex; //Field offset: 0x4C
	public BoneWeight defaultBindBoneWeight; //Field offset: 0x50
	public Color defaultColor; //Field offset: 0x70

	public EActivateBuffer ActivateBuffer
	{
		 get { } //Length: 4
	}

	protected virtual int ArrayOldCapacity
	{
		 get { } //Length: 26
	}

	public BoneWeight[] BoneWeights
	{
		 get { } //Length: 5
	}

	public Color[] Colors
	{
		 get { } //Length: 5
	}

	public bool IsBoneWeightsBufferEnabled
	{
		 get { } //Length: 9
	}

	public bool IsBoneWeightsDataEnabled
	{
		 get { } //Length: 18
	}

	public bool IsColorsEnabled
	{
		 get { } //Length: 233
	}

	public Vector3[] Positions
	{
		 get { } //Length: 5
	}

	public EdVertex[] Vertices
	{
		 get { } //Length: 5
	}

	private static EdVertexPool() { }

	public EdVertexPool() { }

	public void Add(int id, EdElemHeader header, EdVertex vertex, Vector3 position, EdElemOffset elemOffset, BoneWeight boneWeight = null) { }

	public void ApplyBoneWeight(int id, List<Int32> indices, List<Single> weights) { }

	public bool CheckRenderableFlag(int id, EEdRenderableFlag flag) { }

	public void ClearBoneWeights() { }

	public void ClearDead(EdElemDeadOffsetBuffers offsetBuffers) { }

	public void Clone(EdVertexPool destPool) { }

	public void ControlBoneWeight(int id, int boneIndex, float newWeight, int rootBoneindex, bool removeBoneWithZeroWeight = false) { }

	public void Copy(EdVertexPool destPool) { }

	public void Deserialize(int id, int edgeID, EEdRenderableFlag renderableFlag) { }

	public void DisableBoneWeights() { }

	public void DisableColors() { }

	public void DisableRenderableFlag(int id, EEdRenderableFlag flag) { }

	public virtual void Empty() { }

	public void EnableBoneWeights() { }

	public void EnableColors() { }

	public void EnableRenderableFlag(int id, EEdRenderableFlag flag) { }

	public EdVertex Get(int id) { }

	public EActivateBuffer get_ActivateBuffer() { }

	protected virtual int get_ArrayOldCapacity() { }

	public BoneWeight[] get_BoneWeights() { }

	public Color[] get_Colors() { }

	public bool get_IsBoneWeightsBufferEnabled() { }

	public bool get_IsBoneWeightsDataEnabled() { }

	public bool get_IsColorsEnabled() { }

	public Vector3[] get_Positions() { }

	public EdVertex[] get_Vertices() { }

	private void GetBoneWeight(int id, ref List<Int32>& indices, ref List<Single>& weights) { }

	public float GetBoneWeight(int id, int boneIndex) { }

	public BoneWeight GetBoneWeight(int id) { }

	public Color GetColor(int id) { }

	public int GetEdgeID(int id) { }

	public Vector3 GetPos(int id) { }

	public EdVertex GetRef(int id) { }

	public EEdRenderableFlag GetRenderableFlags(int id) { }

	public void Join(EdVertexPool pool, EdElemOffset elemOffset, Matrix4x4 transform) { }

	protected virtual void OnAllocHeap(int size, bool keepData) { }

	private void RecalculateBoneWeight(int lockIndexOf, ref List<Int32>& indices, ref List<Single>& weights, int rootBoneIndex, bool removeBoneWhenWeightZero = false) { }

	public void RemapIDs(EdElemPoolIDMapper idMapper) { }

	internal void RemapWeightIndex(Dictionary<Int32, Int32> bindIndices) { }

	public void SetActiveBuffer(EActivateBuffer active) { }

	public void SetBoneWeight(int id, BoneWeight boneWeight) { }

	public void SetBoneWeight(int id, List<Int32> indices, List<Single> weights) { }

	public void SetBoneWeights(BoneWeight[] newBoneWeights) { }

	public void SetColor(int id, Color color) { }

	public void SetEdgeID(int id, int edgeID) { }

	public void SetPos(int id, Vector3 pos) { }

	public void SetRenderableFlags(int id, EEdRenderableFlag flags) { }

	public void UpdateElement(List<EdElemHeader> headers, List<EdVertex> inVertices, List<Vector3> inPosition, List<BoneWeight> inBoneWeights, List<Color> inColors) { }

	public void ValidateBoneWeight() { }

}

