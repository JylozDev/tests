namespace Tripolygon.UModelerX.Runtime;

[Priority(20)]
[UMPropertyGroup("UModelerX", Category = "Modeling")]
[UMSettings]
public static class OverlayEdMeshSettings
{
	private static readonly PropertiesObject obj; //Field offset: 0x0
	private static float vertexPickingRange; //Field offset: 0x8
	private static float edgePickingRange; //Field offset: 0xC
	private static float vertexOverlaySize; //Field offset: 0x10
	private static Color vertexColor; //Field offset: 0x14
	private static Color edgeColor; //Field offset: 0x24
	private static Color selectedColor; //Field offset: 0x34
	private static Color highlightColor; //Field offset: 0x44
	private static Color seamColor; //Field offset: 0x54
	private static Color sharpEdgeColor; //Field offset: 0x64
	private static Color deformBrushColor; //Field offset: 0x74
	private static Color edgeConstraintActiveDirectionColor; //Field offset: 0x84
	private static Color edgeConstraintDragPreviewColor; //Field offset: 0x94
	private static float wireframeThick; //Field offset: 0xA4
	private static float selectedWireframeThick; //Field offset: 0xA8
	private static bool xRayBackFace; //Field offset: 0xAC
	[CompilerGenerated]
	private static PropertyChangedEventHandler PropertyChanged; //Field offset: 0xB0

	public static event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 245
		[CompilerGenerated]
		 remove { } //Length: 245
	}

	[AffectsSceneView]
	[UMProperty(DefaultValue = "#0000ff", OtherKey = "UModelerX.Ed Mesh.DeformBrushColor")]
	public static Color DeformBrushColor
	{
		 get { } //Length: 91
		 set { } //Length: 159
	}

	[AffectsSceneView]
	[UMProperty(DefaultValue = "#5252526B", OtherKey = "UModelerX.Ed Mesh.EdgeColor")]
	public static Color EdgeColor
	{
		 get { } //Length: 91
		 set { } //Length: 159
	}

	[AffectsSceneView]
	[UMProperty(DisplayName = "Edge Constraint Active Direction Color", DefaultValue = "#FFCC0099", OtherKey = "UModelerX.Ed Mesh.EdgeConstraintActiveDirectionColor")]
	public static Color EdgeConstraintActiveDirectionColor
	{
		 get { } //Length: 94
		 set { } //Length: 162
	}

	[AffectsSceneView]
	[UMProperty(DisplayName = "Edge Constraint Drag Preview Color", DefaultValue = "#000000CC", OtherKey = "UModelerX.Ed Mesh.EdgeConstraintDragPreviewColor")]
	public static Color EdgeConstraintDragPreviewColor
	{
		 get { } //Length: 94
		 set { } //Length: 162
	}

	[AffectsSceneView]
	[UMProperty(DisplayName = "Edge Picking Range", DefaultValue = 5)]
	[ValidationRange(1, 100)]
	public static float EdgePickingRange
	{
		 get { } //Length: 80
		 set { } //Length: 156
	}

	[AffectsSceneView]
	[UMProperty(DefaultValue = "#F6000080", OtherKey = "UModelerX.Ed Mesh.HighlightColor")]
	public static Color HighlightColor
	{
		 get { } //Length: 91
		 set { } //Length: 159
	}

	[AffectsSceneView]
	[UMProperty(DefaultValue = "#FF8000FF", OtherKey = "UModelerX.Ed Mesh.SeamColor")]
	public static Color SeamColor
	{
		 get { } //Length: 91
		 set { } //Length: 159
	}

	[AffectsSceneView]
	[UMProperty(DefaultValue = "#00FF10E6", OtherKey = "UModelerX.Ed Mesh.SelectedColor")]
	public static Color SelectedColor
	{
		 get { } //Length: 91
		 set { } //Length: 159
	}

	[AffectsSceneView]
	[DependencyProperty("WireframeThick")]
	[UMProperty(DefaultValue = 1.5, OtherKey = "UModelerX.Ed Mesh.SelectedWireframeThick")]
	[ValidationRange(0, 5)]
	public static float SelectedWireframeThick
	{
		 get { } //Length: 175
		 set { } //Length: 159
	}

	[AffectsSceneView]
	[UMProperty(DefaultValue = "#21E1C4", OtherKey = "UModelerX.Ed Mesh.SharpEdgeColor")]
	public static Color SharpEdgeColor
	{
		 get { } //Length: 91
		 set { } //Length: 159
	}

	public static Color SoftSelectionHighColor
	{
		 get { } //Length: 15
	}

	public static Color SoftSelectionLowColor
	{
		 get { } //Length: 15
	}

	[AffectsSceneView]
	[UMProperty(DefaultValue = "#1F1F1FFF", OtherKey = "UModelerX.Ed Mesh.VertexColor")]
	public static Color VertexColor
	{
		 get { } //Length: 91
		 set { } //Length: 159
	}

	[AffectsSceneView]
	[UMProperty(DisplayName = "Vertex Size", DefaultValue = 4, OtherKey = "UModelerX.Ed Mesh.VertexOverlaySize")]
	[ValidationRange(0, 50)]
	public static float VertexOverlaySize
	{
		 get { } //Length: 80
		 set { } //Length: 156
	}

	[AffectsSceneView]
	[UMProperty(DisplayName = "Vertex Picking Range", DefaultValue = 10)]
	[ValidationRange(1, 100)]
	public static float VertexPickingRange
	{
		 get { } //Length: 80
		 set { } //Length: 156
	}

	[AffectsSceneView]
	[UMProperty(DefaultValue = 1, OtherKey = "UModelerX.Ed Mesh.WireframeThick")]
	[ValidationRange(0, 5)]
	public static float WireframeThick
	{
		 get { } //Length: 83
		 set { } //Length: 159
	}

	[UMProperty(DefaultValue = True, DisplayName = "X-Ray Backfaces")]
	public static bool XRayBackface
	{
		 get { } //Length: 82
		 set { } //Length: 153
	}

	private static OverlayEdMeshSettings() { }

	[CompilerGenerated]
	public static void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public static Color get_DeformBrushColor() { }

	public static Color get_EdgeColor() { }

	public static Color get_EdgeConstraintActiveDirectionColor() { }

	public static Color get_EdgeConstraintDragPreviewColor() { }

	public static float get_EdgePickingRange() { }

	public static Color get_HighlightColor() { }

	public static Color get_SeamColor() { }

	public static Color get_SelectedColor() { }

	public static float get_SelectedWireframeThick() { }

	public static Color get_SharpEdgeColor() { }

	public static Color get_SoftSelectionHighColor() { }

	public static Color get_SoftSelectionLowColor() { }

	public static Color get_VertexColor() { }

	public static float get_VertexOverlaySize() { }

	public static float get_VertexPickingRange() { }

	public static float get_WireframeThick() { }

	public static bool get_XRayBackface() { }

	private static void InvokePropertyChangedEvent(string propertyName) { }

	[CompilerGenerated]
	public static void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public static void set_DeformBrushColor(Color value) { }

	public static void set_EdgeColor(Color value) { }

	public static void set_EdgeConstraintActiveDirectionColor(Color value) { }

	public static void set_EdgeConstraintDragPreviewColor(Color value) { }

	public static void set_EdgePickingRange(float value) { }

	public static void set_HighlightColor(Color value) { }

	public static void set_SeamColor(Color value) { }

	public static void set_SelectedColor(Color value) { }

	public static void set_SelectedWireframeThick(float value) { }

	public static void set_SharpEdgeColor(Color value) { }

	public static void set_VertexColor(Color value) { }

	public static void set_VertexOverlaySize(float value) { }

	public static void set_VertexPickingRange(float value) { }

	public static void set_WireframeThick(float value) { }

	public static void set_XRayBackface(bool value) { }

}

