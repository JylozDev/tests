namespace Tripolygon.UModelerX.Runtime;

public class MeshWeightTransferCommand : RiggingCommand
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<Int32, Single>, Single> <>9__9_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal float <MixWeights>b__9_1(KeyValuePair<Int32, Single> x) { }

	}

	[SerializeField]
	private BoneWeight[] backupBoneWeights; //Field offset: 0x60
	[SerializeField]
	private RiggingData transRiggingData; //Field offset: 0x68
	[SerializeField]
	private BoneWeight[] transBoneWeights; //Field offset: 0x70
	private Dictionary<Int32, Int32> sourceIndexToIndex; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private SkinnedMeshRenderer <SkinnedMeshRenderer>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Matrix4x4 <LocalToWorldMatrix>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private bool <IsRaycast>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private float <Range>k__BackingField; //Field offset: 0xCC
	[CompilerGenerated]
	[SerializeField]
	private float <BlurWeight>k__BackingField; //Field offset: 0xD0

	public float BlurWeight
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 155
	}

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public bool IsRaycast
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Matrix4x4 LocalToWorldMatrix
	{
		[CompilerGenerated]
		 get { } //Length: 47
		[CompilerGenerated]
		 set { } //Length: 44
	}

	public float Range
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public SkinnedMeshRenderer SkinnedMeshRenderer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public MeshWeightTransferCommand() { }

	public MeshWeightTransferCommand(SkinnedMeshRenderer inSkinnedMeshRenderer, Matrix4x4 inLocalToWorldMatrix, float inRange, bool inIsRaycast, float inBlurWeight) { }

	[CompilerGenerated]
	private bool <MixWeights>b__9_0(KeyValuePair<Int32, Single> a) { }

	public virtual void BackupData() { }

	[CompilerGenerated]
	public float get_BlurWeight() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public bool get_IsRaycast() { }

	[CompilerGenerated]
	public Matrix4x4 get_LocalToWorldMatrix() { }

	[CompilerGenerated]
	public float get_Range() { }

	[CompilerGenerated]
	public SkinnedMeshRenderer get_SkinnedMeshRenderer() { }

	private void MixWeights(BoneWeight[] boneWeights, Vector3 barycentric, out List<Int32>& indices, out List<Single>& weights) { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	public virtual void RestoreData() { }

	[CompilerGenerated]
	public void set_BlurWeight(float value) { }

	[CompilerGenerated]
	public void set_IsRaycast(bool value) { }

	[CompilerGenerated]
	public void set_LocalToWorldMatrix(Matrix4x4 value) { }

	[CompilerGenerated]
	public void set_Range(float value) { }

	[CompilerGenerated]
	public void set_SkinnedMeshRenderer(SkinnedMeshRenderer value) { }

	private void TransferWeight(Vector3[] vertices, Vector3[] normals, Vector4[] tangents, Vector2[] uv, Color[] colors, BoneWeight[] boneWeights, Int32[] indices, Vector3 barycentric, ref EdVertexHelper targetVertex) { }

}

