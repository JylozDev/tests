namespace Tripolygon.UModelerX.Runtime;

public class SourceMesh : ScriptableObject, IUMXBuildObject, ISerializationCallbackReceiver, IElemPickerMethods
{
	public Action TreeViewSelectionChange; //Field offset: 0x18
	public RiggingMeshRender riggingMeshRender; //Field offset: 0x20
	[CompilerGenerated]
	private EventHandler RiggingAcivate; //Field offset: 0x28
	[CompilerGenerated]
	private EventHandler RiggingBindUpdated; //Field offset: 0x30
	[CompilerGenerated]
	private EventHandler RiggingSelectionUpdated; //Field offset: 0x38
	[CompilerGenerated]
	private EventHandler RiggingRootBoneChanged; //Field offset: 0x40
	[CompilerGenerated]
	private EventHandler RiggingBoneExcludeWeightChanged; //Field offset: 0x48
	[CompilerGenerated]
	private EventHandler RiggingBoneIKTargetChanged; //Field offset: 0x50
	[SerializeField]
	private EdMesh edMesh; //Field offset: 0x58
	[SerializeField]
	private string sourceGUID; //Field offset: 0x60
	private EdMesh operatedEdMesh; //Field offset: 0x68
	[FormerlySerializedAs("lastOperatedBuidVersion")]
	[SerializeField]
	private EdBuildVersion lastOperatedBuildVersion; //Field offset: 0x70
	[SerializeField]
	private RenderableMesh renderableMesh; //Field offset: 0x98
	[SerializeField]
	private EdElemSelection elemSelection; //Field offset: 0xA0
	public List<String> materialsPath; //Field offset: 0xA8
	[SerializeField]
	private bool enableRiggingData; //Field offset: 0xB0
	[SerializeField]
	private RiggingData riggingData; //Field offset: 0xB8
	[SerializeField]
	public List<Int32> SelectedIDs; //Field offset: 0xC0
	[SerializeField]
	public int LastClickedID; //Field offset: 0xC8
	[SerializeField]
	public List<Int32> ExpandedIDs; //Field offset: 0xD0
	private UModelerXEditableMesh Modeler; //Field offset: 0xD8
	private EdMesh saveTemporary; //Field offset: 0xE0
	private EditorMeshes editorMeshes; //Field offset: 0xE8
	private EdBuildVersion buildRenderableTemp; //Field offset: 0xF0
	private bool applyAnimation; //Field offset: 0x118

	public event EventHandler RiggingAcivate
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler RiggingBindUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler RiggingBoneExcludeWeightChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler RiggingBoneIKTargetChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler RiggingRootBoneChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler RiggingSelectionUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public int CurrentMaterialIndex
	{
		 get { } //Length: 75
		 set { } //Length: 99
	}

	public EdElemSelection ElemSelection
	{
		 get { } //Length: 8
	}

	public bool EnableRiggingData
	{
		 get { } //Length: 8
	}

	public MaterialCollection Materials
	{
		 get { } //Length: 22
	}

	public EdBuildVersion MeshBuildVersion
	{
		 get { } //Length: 29
	}

	public override List<Int32> OnlyEdges
	{
		 get { } //Length: 42
	}

	public override List<Int32> OnlyVertices
	{
		 get { } //Length: 42
	}

	public EdBuildVersion OperatedBuildVersion
	{
		 get { } //Length: 5
	}

	public EdBuildVersion RenderableBuildVersion
	{
		 get { } //Length: 210
		 set { } //Length: 298
	}

	public RiggingData RiggingData
	{
		 get { } //Length: 8
	}

	public RiggingMeshRender RiggingMeshRender
	{
		 get { } //Length: 5
	}

	public Transform RootBone
	{
		 get { } //Length: 18
	}

	public Transform RootBoneField
	{
		 get { } //Length: 18
	}

	public Transform SelectedAllBone
	{
		 get { } //Length: 79
	}

	public int SelectedAllBoneIndex
	{
		 get { } //Length: 221
	}

	public Transform SelectSymmetricBone
	{
		 get { } //Length: 520
	}

	public Transform SkinedMeshRendererRootBone
	{
		 get { } //Length: 22
	}

	public Transform SkinedMeshRendererRootBoneField
	{
		 get { } //Length: 22
	}

	private override bool Tripolygon.UModelerX.Runtime.IElemPickerMethods.ApplyAnimation
	{
		private get { } //Length: 8
	}

	private SourceMesh() { }

	[CompilerGenerated]
	public void add_RiggingAcivate(EventHandler value) { }

	[CompilerGenerated]
	public void add_RiggingBindUpdated(EventHandler value) { }

	[CompilerGenerated]
	public void add_RiggingBoneExcludeWeightChanged(EventHandler value) { }

	[CompilerGenerated]
	public void add_RiggingBoneIKTargetChanged(EventHandler value) { }

	[CompilerGenerated]
	public void add_RiggingRootBoneChanged(EventHandler value) { }

	[CompilerGenerated]
	public void add_RiggingSelectionUpdated(EventHandler value) { }

	public void Build(bool bTopologyChanged) { }

	public void Build(EdBuildHint hint) { }

	public void BuildBindPoses() { }

	public bool CheckEdMesh() { }

	public void ClearRiggingData() { }

	public void Clone(SourceMesh destMesh) { }

	private void CompileRiggingMesh(EdBuildHint inHint) { }

	public void ComplieOperatedMesh(EdBuildHint inHint) { }

	public void DisableRigging() { }

	public void DoneSaveMesh() { }

	public void EnableRigging(Transform inModelTransform, Transform inRootBone = null, Transform inSkinnedMeshRendererRootBoneRootBone = null) { }

	public int get_CurrentMaterialIndex() { }

	public EdElemSelection get_ElemSelection() { }

	public bool get_EnableRiggingData() { }

	public MaterialCollection get_Materials() { }

	public EdBuildVersion get_MeshBuildVersion() { }

	public override List<Int32> get_OnlyEdges() { }

	public override List<Int32> get_OnlyVertices() { }

	public EdBuildVersion get_OperatedBuildVersion() { }

	public EdBuildVersion get_RenderableBuildVersion() { }

	public RiggingData get_RiggingData() { }

	public RiggingMeshRender get_RiggingMeshRender() { }

	public Transform get_RootBone() { }

	public Transform get_RootBoneField() { }

	public Transform get_SelectedAllBone() { }

	public int get_SelectedAllBoneIndex() { }

	public Transform get_SelectSymmetricBone() { }

	public Transform get_SkinedMeshRendererRootBone() { }

	public Transform get_SkinedMeshRendererRootBoneField() { }

	private static List<Transform> GetBoneParentChain(Transform bone) { }

	public override EdBuildVersion GetBuildVersion() { }

	public EditorMeshes GetEditorMeshes() { }

	public override EdMesh GetEdMesh() { }

	public override Mesh GetFaceEditorMesh() { }

	public UModelerXEditableMesh GetModeler() { }

	internal RenderableMesh GetOldRenderableMesh() { }

	public EdMesh GetOperatedEdMesh() { }

	public override Mesh GetPickingMesh(EditorMeshIndex editorMeshIndex) { }

	public RenderableMesh GetRenderableMesh() { }

	private string GetRendererGUID() { }

	public EdElemSelection GetSelection() { }

	public Transform GetTM() { }

	public void InitailizeEdMesh() { }

	internal void Initialize(UModelerXEditableMesh inModeler) { }

	private void InitMeshResources() { }

	private void InitRiggingMeshResoruce() { }

	public void InitRiggingTrasnform() { }

	public void InitVersion() { }

	public bool IsDetectRiggingChange() { }

	private static bool IsSymmetricParentChain(List<Transform> chainA, List<Transform> chainB) { }

	internal bool IsUsed() { }

	public Dictionary<Int32, Int32> JoinMaterial(List<Material> sourceMaterials) { }

	public void LoadRiggingData() { }

	private void Materials_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) { }

	internal void OnDuplicate(UModelerXEditableMesh inModeler) { }

	internal void OnRiggingActivated(EventArgs e) { }

	private void OnRiggingUpdated(EventArgs e) { }

	public void OnRootBoneChanged(EventArgs e) { }

	public void OnSelectChanged() { }

	private static Vector3 PointOnLine(Vector3 p1, Vector3 p2, Vector3 p) { }

	public void PrepareSaveMesh() { }

	internal void Release() { }

	[CompilerGenerated]
	public void remove_RiggingAcivate(EventHandler value) { }

	[CompilerGenerated]
	public void remove_RiggingBindUpdated(EventHandler value) { }

	[CompilerGenerated]
	public void remove_RiggingBoneExcludeWeightChanged(EventHandler value) { }

	[CompilerGenerated]
	public void remove_RiggingBoneIKTargetChanged(EventHandler value) { }

	[CompilerGenerated]
	public void remove_RiggingRootBoneChanged(EventHandler value) { }

	[CompilerGenerated]
	public void remove_RiggingSelectionUpdated(EventHandler value) { }

	internal void ResetOldRenderableMesh() { }

	public void ResetPoses() { }

	private void RiggingActivate() { }

	private void RiggingData_RiggingRootBoneChanged(object sender, EventArgs e) { }

	private void RootBoneChanged() { }

	public void SelectChanged(IEnumerable<Transform> bones) { }

	public void set_CurrentMaterialIndex(int value) { }

	public void set_RenderableBuildVersion(EdBuildVersion value) { }

	public void SetBoneExcludeWeight(int selectedBoneIndex, bool value) { }

	public override void SetDirty(UMXCommandModificationType inModificationType, EdBuildHint inHint) { }

	public void SetIKTarget(Transform bone, bool value) { }

	public void SetModeler(UModelerXEditableMesh inModeler) { }

	internal void SetOldRenderableMesh(RenderableMesh renderableMesh) { }

	public void SetOperatedBuildVersion() { }

	public void SetOperatedBuildVersion(EdBuildVersion inVersion) { }

	public void SetOperatedMesh(EdMesh edMesh) { }

	public void SetPoseTRS(PathData[] bonePathes, Matrix4x4[] defulatPoses, Transform[] bindSourceBones) { }

	private override bool Tripolygon.UModelerX.Runtime.IElemPickerMethods.get_ApplyAnimation() { }

	private override ComputeMesh Tripolygon.UModelerX.Runtime.IElemPickerMethods.GetComputePickingMesh() { }

	private override Transform Tripolygon.UModelerX.Runtime.IElemPickerMethods.GetTM() { }

	public void UModelerizeBonesData(Transform sourceRootBone, Transform newRootbone, Transform newSkinnedMeshRootbone, Transform[] bindSourceBones, Matrix4x4[] bindPoses) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	private void UpdateBoneData() { }

	public void UpdateBoneIndices(bool edMeshBuild) { }

	public void UpdateBuildVersion(ref EdBuildHint inHint) { }

	public void UpdateDefaultBindBoneWeight() { }

	public void UpdateRiggingBuild(bool bTopologyChanged = false) { }

	public void UpdateRiggingMeshRender() { }

	public void UpdateSymmetry(bool symmetryMode) { }

	public void UpdatetPolePosition(int selectedBoneIndex, Vector3 position) { }

}

