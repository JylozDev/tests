namespace Tripolygon.UModelerX.Runtime;

public class AutoWeightCommand : RiggingCommand
{
	[SerializeField]
	private BoneWeight[] backupBoneWeights; //Field offset: 0x60
	[SerializeField]
	private RiggingData transRiggingData; //Field offset: 0x68
	[SerializeField]
	private BoneWeight[] transBoneWeights; //Field offset: 0x70
	private Dictionary<Int32, Int32> sourceIndexToIndex; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private Matrix4x4 <LocalToWorldMatrix>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private float <BlendWidth>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private float <NormalBias>k__BackingField; //Field offset: 0xC4

	public float BlendWidth
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public Matrix4x4 LocalToWorldMatrix
	{
		[CompilerGenerated]
		 get { } //Length: 47
		[CompilerGenerated]
		 set { } //Length: 44
	}

	public float NormalBias
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public AutoWeightCommand(Matrix4x4 inLocalToWorldMatrix, float blendWidth, float normalBias) { }

	public AutoWeightCommand() { }

	private static void AddEdge(HashSet<UInt64> list, int idx1, int idx2) { }

	private bool ApplyAutoWeight(float blurrange, float normalBias) { }

	public virtual void BackupData() { }

	private static BoneWeight[] BlurBlendWeights(Vector3[] vertices, Int32[] boneindex, int boundcount, Int32[] triangles, float blendlength) { }

	public int CountBones() { }

	private static int FindNearestBone(Vector3 p, Vector3 n, List<RiggingBone> lines, List<RiggingBone> bindbones, float normalBias) { }

	[CompilerGenerated]
	public float get_BlendWidth() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public Matrix4x4 get_LocalToWorldMatrix() { }

	[CompilerGenerated]
	public float get_NormalBias() { }

	private static ulong Hash(int idx1, int idx2) { }

	private bool IsExcludeWeight(RiggingBone bone) { }

	private bool IsExcludeWeight(RiggingBone bone, RiggingData transRiggingData) { }

	private static float MinDistance(Vector3 v, List<Vector3> point) { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	public virtual void RestoreData() { }

	[CompilerGenerated]
	public void set_BlendWidth(float value) { }

	[CompilerGenerated]
	public void set_LocalToWorldMatrix(Matrix4x4 value) { }

	[CompilerGenerated]
	public void set_NormalBias(float value) { }

	private static void SpreadWeight(Vector3[] vertices, BoneWeight[] boneweight, List<Int32> vtx, List<Vector3> point, int bone, float length) { }

}

