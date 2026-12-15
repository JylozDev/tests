namespace Tripolygon.UModelerX.Runtime;

public class RiggingData
{
	internal class BoneBuildData
	{
		public Vector3[] guidePoint; //Field offset: 0x10
		public Int32[] midInfo5; //Field offset: 0x18
		public Int32[] guideLine; //Field offset: 0x20
		public String[] boneName; //Field offset: 0x28
		public Int32[] symmetryInfo; //Field offset: 0x30
		public Transform rootBone; //Field offset: 0x38
		public Vector3[] midPoint; //Field offset: 0x40

		public BoneBuildData() { }

	}

	[CompilerGenerated]
	private EventHandler RiggingBoneBuildUpdate; //Field offset: 0x10
	[SerializeField]
	private BoneBuildData _boneBuildData; //Field offset: 0x18
	[SerializeField]
	public Transform modelTransform; //Field offset: 0x20
	[SerializeField]
	private Transform rootBone; //Field offset: 0x28
	[SerializeField]
	private Transform skinnedMeshRendererRootBone; //Field offset: 0x30
	[SerializeField]
	private RiggingBoneTree boneTree; //Field offset: 0x38
	[FormerlySerializedAs("bindAllPosesTRS")]
	[SerializeField]
	public UMXTRS[] AllBonesPoseTRS; //Field offset: 0x40
	[SerializeField]
	private UMXTRS[] allBonesPoseLocalTRS; //Field offset: 0x48
	[FormerlySerializedAs("bindAllTransform")]
	[SerializeField]
	private Transform[] allBonesTransform; //Field offset: 0x50
	[SerializeField]
	private RiggingExtraDataCollection[] riggingExtraDataCollection; //Field offset: 0x58
	[SerializeField]
	private AvatarData avatarData; //Field offset: 0x60
	private HumanDescription humanDescription; //Field offset: 0x68
	[FormerlySerializedAs("bindAllPosesNames")]
	[SerializeField]
	public PathData[] allBonesPoseName; //Field offset: 0xA8
	[CompilerGenerated]
	private EventHandler RiggingRootBoneChanged; //Field offset: 0xB0
	[CompilerGenerated]
	private EventHandler RiggingExtraDataChanged; //Field offset: 0xB8
	[SerializeField]
	public RiggingAllTransformPathData AllTransformNames; //Field offset: 0xC0
	[SerializeField]
	public PathData rootBoneName; //Field offset: 0xD8
	[FormerlySerializedAs("bindPoses")]
	[SerializeField]
	public Matrix4x4[] bindBonesPose; //Field offset: 0xE0
	[FormerlySerializedAs("boneNames")]
	[SerializeField]
	public PathData[] bindBonesName; //Field offset: 0xE8

	public event EventHandler RiggingBoneBuildUpdate
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler RiggingExtraDataChanged
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event EventHandler RiggingRootBoneChanged
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public UMXTRS[] AllBonesPoseLocalTRS
	{
		 get { } //Length: 556
	}

	public int AllBonesPoseLocalTRSLength
	{
		 get { } //Length: 14
	}

	public Transform[] AllBonesTransform
	{
		 get { } //Length: 5
	}

	public AvatarData AvatarData
	{
		 get { } //Length: 5
	}

	public BoneBuildData boneBuildData
	{
		 get { } //Length: 197
	}

	public RiggingBoneTree BoneTree
	{
		 get { } //Length: 5
	}

	public HumanDescription HumanDescription
	{
		 get { } //Length: 41
		 set { } //Length: 174
	}

	public RiggingExtraDataCollection[] RiggingExtraDataCollection
	{
		 get { } //Length: 26
	}

	public Transform RootBone
	{
		 get { } //Length: 5
	}

	public Transform SkinnedMeshRendererRootBone
	{
		 get { } //Length: 115
	}

	public RiggingData() { }

	[CompilerGenerated]
	public void add_RiggingBoneBuildUpdate(EventHandler value) { }

	[CompilerGenerated]
	public void add_RiggingExtraDataChanged(EventHandler value) { }

	[CompilerGenerated]
	public void add_RiggingRootBoneChanged(EventHandler value) { }

	public HumanDescription AddHumanBoneByTrnasformNames(UModelerXEditableMesh modelerMesh, HumanDescription humanDescription) { }

	public void AllocAllBonesPoseLocalTRS() { }

	public void BuildBoneTree() { }

	public void ClearRiggingData() { }

	public RiggingData Clone() { }

	public void Copy(RiggingData source) { }

	public T FindExtraData(Predicate<T> predicate) { }

	public int FindUMXTRSIndex(PathData newBoneName) { }

	public UMXTRS[] get_AllBonesPoseLocalTRS() { }

	public int get_AllBonesPoseLocalTRSLength() { }

	public Transform[] get_AllBonesTransform() { }

	public AvatarData get_AvatarData() { }

	public BoneBuildData get_boneBuildData() { }

	public RiggingBoneTree get_BoneTree() { }

	public HumanDescription get_HumanDescription() { }

	public RiggingExtraDataCollection[] get_RiggingExtraDataCollection() { }

	public Transform get_RootBone() { }

	public Transform get_SkinnedMeshRendererRootBone() { }

	public RiggingDataBackup GetBackupRiggingData() { }

	public Vector3 GetBoneBuildPoint(int index) { }

	public int GetBoneIndex(string name) { }

	public int GetBoneIndex(Transform targetBone) { }

	public PathData[] GetBonesPathData(List<Transform> boneTransforms) { }

	private int GetChildBoneCounts(Transform searchTransform) { }

	private int GetHumanBoneIndex(string boneName) { }

	public Nullable<HumanDescription> GetHumanDescription() { }

	public UMXTRS[] GetPosesData() { }

	public int GetRootBoneIndex() { }

	public PathData GetRootBoneName() { }

	public PathData GetSkinnedMeshRendererRootBoneName() { }

	internal void InitExtraData(int dataCount) { }

	internal void InitRootBoneName(Transform inModelTransform) { }

	internal void InitTransformsFromBoneNames(Transform inModelTransform) { }

	internal void InitTransformsFromBoneNames() { }

	public bool IsDetectChange(UModelerXEditableMesh modeler) { }

	internal void LoadRiggingData(Transform inModelTransform) { }

	public void OnDuplicate(Transform inModelTransform) { }

	public void RebindDefaultPoses() { }

	public void RegenarationLocalTrasnform() { }

	internal void ReindexBindBones(EdMesh edMesh) { }

	public Int32[] Remapping(RiggingData sourceRiggingData) { }

	public void RemapRiggingData() { }

	[CompilerGenerated]
	public void remove_RiggingBoneBuildUpdate(EventHandler value) { }

	[CompilerGenerated]
	public void remove_RiggingExtraDataChanged(EventHandler value) { }

	[CompilerGenerated]
	public void remove_RiggingRootBoneChanged(EventHandler value) { }

	public void ResetAllBonesPoseLocalTRS() { }

	public void ResetBoneBuildData() { }

	public void ResetEnvelopes(int index) { }

	public void ResetPoses() { }

	public void RestoreRiggingData(RiggingDataBackup backupData) { }

	public void set_HumanDescription(HumanDescription value) { }

	public void SetAllBones() { }

	public void SetBindBonesName(Transform anotherRootBone, List<Transform> boneTransforms) { }

	public void SetBindBonesName(List<Transform> boneTransforms) { }

	public void SetPoseTRS(PathData[] bonePathes, Matrix4x4[] defulatPoses, Transform[] bindSourceBones) { }

	public void SetSkinnedMeshRendererRootTranform(Transform inSkinnedMeshRendererRootBoneRootBone) { }

	public void SetTranform(Transform inModelTransform, Transform inRootBone, Transform inSkinnedMeshRendererRootBoneRootBone) { }

	public void SetTranform(Transform inModelTransform, Transform inRootBone) { }

	public void UpdateBoneBuildData(Vector3[] points, Vector3[] midpoint, Int32[] lines, String[] boneNames, Int32[] midinfo, Int32[] symmetry, Vector3 pivot, Transform rootbone) { }

	public void UpdateBonePoint(int index, Vector3 pos) { }

	protected void UpdateExtraData() { }

}

