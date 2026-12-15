namespace Tripolygon.UModelerX.Runtime;

[Priority(20)]
[UMPropertyGroup]
[UMXModifier(DocumentUrl = "modeling/decimate-modifier")]
public class DecimateModifier : OperatorModifier
{
	internal class DecimateModifierCache
	{
		private EditorMeshes editorMeshes; //Field offset: 0x10
		private UModelerXEditableMesh modeler; //Field offset: 0x18
		private EdMesh edMesh; //Field offset: 0x20

		public DecimateModifierCache() { }

		public void Build(UModelerXEditableMesh modeler, EdMesh mesh) { }

		public void Init() { }

		public void Render(EdElemSelection edElemSelection) { }

	}

	internal struct Properties
	{
		public bool PreserveBorderEdges; //Field offset: 0x0
		public bool PreserveUVSeamEdges; //Field offset: 0x1
		public bool PreserveUVFoldoverEdges; //Field offset: 0x2
		public bool PreserveSurfaceCurvature; //Field offset: 0x3
		public bool EnableSmartLink; //Field offset: 0x4
		public int MaxIterationCount; //Field offset: 0x8
		public float Agressiveness; //Field offset: 0xC
		public float Ratio; //Field offset: 0x10
		public bool PreviewOverlay; //Field offset: 0x14
		public bool BuildOnChange; //Field offset: 0x15
		public float BorderEdgeAngleThreshold; //Field offset: 0x18

	}

	public Properties properties; //Field offset: 0xD8
	private DecimateModifierCache decimateCache; //Field offset: 0xF8

	[UMProperty(DefaultValue = 0.5, Comment = "Sets the agressiveness of the mesh simplification. 0 = minimal reduction, 1 = maximum reduction.")]
	[ValidationRange(0, 1)]
	public float Agressiveness
	{
		 get { } //Length: 9
		 set { } //Length: 105
	}

	[UMProperty(DisplayName = "  Border Edge Angle Threshold", DefaultValue = 170, Comment = "Border Vertex Preservation Angle Threshold (Degrees). Angles larger than this are considered straight lines, allowing collapse.")]
	[ValidationRange(90, 180)]
	public float BorderEdgeAngleThreshold
	{
		 get { } //Length: 9
		 set { } //Length: 105
	}

	[UMProperty(DefaultValue = True)]
	public bool BuildOnChange
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	public DecimateModifierCache DecimateCache
	{
		 get { } //Length: 8
	}

	[UMProperty(DefaultValue = False, Comment = "sets if a feature for smarter vertex linking should be enabled, reducing artifacts in the decimated result at the cost of a slightly more expensive initialization by treating vertices at the same position as the same vertex while separating the attributes.")]
	public bool EnableSmartLink
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	[UMProperty(DefaultValue = 100, Comment = "sets the maximum iteration count. Higher number is more expensive but can bring you closer to your target quality.Sometimes a lower maximum count might be desired in order to lower the performance cost.")]
	[ValidationRange(1, 100)]
	public int MaxIterationCount
	{
		 get { } //Length: 7
		 set { } //Length: 103
	}

	[UMProperty(DefaultValue = True, Comment = "sets if the border edges should be preserved")]
	public bool PreserveBorderEdges
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	[UMProperty(DefaultValue = False, Comment = "sets If surface curvature should be preserved")]
	public bool PreserveSurfaceCurvature
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	[UMProperty(DisplayName = "  Preserve UVFoldover Edges", DefaultValue = False, Comment = "sets if the UV foldover edges should be preserved")]
	public bool PreserveUVFoldoverEdges
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	[UMProperty(DisplayName = "  Preserve UVSeam Edges", DefaultValue = False, Comment = "sets if the UV seam edges should be preserved")]
	public bool PreserveUVSeamEdges
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	[UMProperty(DefaultValue = True)]
	public bool PreviewOverlay
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	[UMProperty(DefaultValue = 0.7)]
	[ValidationRange(0, 1)]
	public float Ratio
	{
		 get { } //Length: 9
		 set { } //Length: 105
	}

	public DecimateModifier() { }

	protected virtual void AdditionalCheck(ref EdBuildHint hint) { }

	public void Build() { }

	private void BuildOverlayMesh(EdMesh decimatedMesh) { }

	public float get_Agressiveness() { }

	public float get_BorderEdgeAngleThreshold() { }

	public bool get_BuildOnChange() { }

	public DecimateModifierCache get_DecimateCache() { }

	public bool get_EnableSmartLink() { }

	public int get_MaxIterationCount() { }

	public bool get_PreserveBorderEdges() { }

	public bool get_PreserveSurfaceCurvature() { }

	public bool get_PreserveUVFoldoverEdges() { }

	public bool get_PreserveUVSeamEdges() { }

	public bool get_PreviewOverlay() { }

	public float get_Ratio() { }

	[DependencyProperty("PreserveBorderEdges")]
	[DependencyProperty("PreserveUVSeamEdges")]
	[DependencyProperty("PreserveUVFoldoverEdges")]
	[DependencyProperty("PreserveSurfaceCurvature")]
	[DependencyProperty("EnableSmartLink")]
	[DependencyProperty("MaxIterationCount")]
	[DependencyProperty("Agressiveness")]
	[DependencyProperty("Ratio")]
	[DependencyProperty("BorderEdgeAngleThreshold")]
	[SupressWarning]
	private void InvokeBuild() { }

	public virtual EdMesh Operate(EdMesh inputMesh, ref bool bTopologyChanged, ref EdBuildHint hint) { }

	public virtual EdMesh Operate(EdMesh inputMesh, EdBuildHint hint) { }

	public void set_Agressiveness(float value) { }

	public void set_BorderEdgeAngleThreshold(float value) { }

	public void set_BuildOnChange(bool value) { }

	public void set_EnableSmartLink(bool value) { }

	public void set_MaxIterationCount(int value) { }

	public void set_PreserveBorderEdges(bool value) { }

	public void set_PreserveSurfaceCurvature(bool value) { }

	public void set_PreserveUVFoldoverEdges(bool value) { }

	public void set_PreserveUVSeamEdges(bool value) { }

	public void set_PreviewOverlay(bool value) { }

	public void set_Ratio(float value) { }

	[DependencyProperty("PreviewOverlay")]
	public void UpdateOverlay() { }

}

