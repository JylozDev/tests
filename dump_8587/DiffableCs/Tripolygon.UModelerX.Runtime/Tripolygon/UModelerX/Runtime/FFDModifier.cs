namespace Tripolygon.UModelerX.Runtime;

public abstract class FFDModifier : OperatorModifier
{
	internal struct Properties
	{
		[HideInInspector]
		public Vector3[] Points; //Field offset: 0x0
		[HideInInspector]
		public Vector3 BoundMin; //Field offset: 0x8
		[HideInInspector]
		public Vector3 BoundMax; //Field offset: 0x14

	}

	[SerializeField]
	public Properties properties; //Field offset: 0xD8
	[SerializeField]
	private FFDCageMesh cageMesh; //Field offset: 0xF8
	private EdMesh inputMesh; //Field offset: 0x100
	[CompilerGenerated]
	private FFDCageMeshSelection <CageMeshSelection>k__BackingField; //Field offset: 0x108

	public FFDCageMesh CageMesh
	{
		 get { } //Length: 8
	}

	public FFDCageMeshSelection CageMeshSelection
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public abstract int CageSegment
	{
		 get { } //Length: 0
	}

	public EdMesh InputMesh
	{
		 get { } //Length: 8
	}

	protected FFDModifier() { }

	protected virtual void AdditionalCheck(ref EdBuildHint hint) { }

	private Vector3[] DefaultPoints(Vector3 boundMin, Vector3 boundMax, int segment) { }

	public FFDCageMesh get_CageMesh() { }

	[CompilerGenerated]
	public FFDCageMeshSelection get_CageMeshSelection() { }

	public abstract int get_CageSegment() { }

	public EdMesh get_InputMesh() { }

	private Bounds GetBound(EdMesh edMesh) { }

	public virtual EditorMeshes GetEditorMeshes() { }

	public EdMesh GetPickingMesh() { }

	public virtual EdElemSelection GetSelection() { }

	private void Init(EdMesh inputMesh) { }

	private void InitCageMeshProperties(Bounds bound) { }

	private void InitSeletionHighlight() { }

	protected virtual void OnAfterDeserialize() { }

	public virtual void OnDuplicate(UModelerXEditableMesh modelerMesh, string sourceName) { }

	protected virtual void OnEnabled(EventArgs e) { }

	protected virtual void OnEnter() { }

	protected virtual void OnInitialize() { }

	protected virtual void OnTransformAllElement(Matrix4x4 applyMatrix4x4) { }

	public virtual EdMesh Operate(EdMesh inputMesh, ref bool bTopologyChanged, ref EdBuildHint hint) { }

	public virtual EdMesh Operate(EdMesh inputMesh, EdBuildHint hint) { }

	public void ResetProperties() { }

	[CompilerGenerated]
	public void set_CageMeshSelection(FFDCageMeshSelection value) { }

}

