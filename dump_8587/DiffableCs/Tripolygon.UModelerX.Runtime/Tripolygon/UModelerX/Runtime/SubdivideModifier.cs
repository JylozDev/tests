namespace Tripolygon.UModelerX.Runtime;

[Priority(90)]
[UMPropertyGroup(typeof(SubdivideModifier))]
[UMXModifier(DocumentUrl = "modeling/subdivide-modifier")]
public class SubdivideModifier : OperatorModifier
{
	[SerializeField]
	private int Level; //Field offset: 0xD8
	[SerializeField]
	private VtxBoundaryInterpolation interpolation; //Field offset: 0xDC
	[SerializeField]
	private FVarLinearInterpolation fVarLinearInterpolation; //Field offset: 0xE0
	[SerializeField]
	private bool autoSmoothingGroup; //Field offset: 0xE4
	[SerializeField]
	private bool previewOverlay; //Field offset: 0xE5
	private SubdivideModifierCache modifierCache; //Field offset: 0xE8
	private EditorMeshes subdividedEditorMeshes; //Field offset: 0xF0

	[UMProperty]
	public bool AutoSmoothingGroup
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	[UMProperty(DefaultValue = VtxBoundaryInterpolation::EdgeOnly (1))]
	public VtxBoundaryInterpolation Interpolation
	{
		 get { } //Length: 7
		 set { } //Length: 103
	}

	[UMProperty(DisplayName = "UV Interpolation")]
	public FVarLinearInterpolation LinearInterpolation
	{
		 get { } //Length: 7
		 set { } //Length: 103
	}

	[AffectsSceneView]
	[UMProperty]
	public bool PreviewOverlay
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	[SelectionGridEditor(ColumnCount = 6)]
	[UMMetadata("independentCommand", True)]
	[UMProperty]
	[ValidationSet(new IL2CPP_TYPE_OBJECT[] {0, 1, 2, 3, 4, 5})]
	public int SubdivisionLevel
	{
		 get { } //Length: 7
		 set { } //Length: 103
	}

	public SubdivideModifier() { }

	protected virtual void AdditionalCheck(ref EdBuildHint hint) { }

	private void BuildOverlay(EdMesh subdividedMesh) { }

	public bool get_AutoSmoothingGroup() { }

	public VtxBoundaryInterpolation get_Interpolation() { }

	public FVarLinearInterpolation get_LinearInterpolation() { }

	public bool get_PreviewOverlay() { }

	public int get_SubdivisionLevel() { }

	public virtual EditorMeshes GetEditorMeshes() { }

	[OnPropertyChanged("SubdivisionLevel")]
	[OnPropertyChanged("Interpolation")]
	[OnPropertyChanged("LinearInterpolation")]
	[OnPropertyChanged("AutoSmoothingGroup")]
	private void InvokeBuild() { }

	[OnPropertyChanged("PreviewOverlay")]
	private void OnPreviewOverlayChanged() { }

	public virtual EdMesh Operate(EdMesh inputMesh, EdBuildHint hint) { }

	public virtual EdMesh Operate(EdMesh inputMesh, ref bool bTopologyChanged, ref EdBuildHint hint) { }

	public virtual void ResetCache() { }

	public void set_AutoSmoothingGroup(bool value) { }

	public void set_Interpolation(VtxBoundaryInterpolation value) { }

	public void set_LinearInterpolation(FVarLinearInterpolation value) { }

	public void set_PreviewOverlay(bool value) { }

	public void set_SubdivisionLevel(int value) { }

	internal void SetModifierData(int level, VtxBoundaryInterpolation interpolation, FVarLinearInterpolation fVarLinearInterpolation, bool autoSmoothingGroup) { }

}

