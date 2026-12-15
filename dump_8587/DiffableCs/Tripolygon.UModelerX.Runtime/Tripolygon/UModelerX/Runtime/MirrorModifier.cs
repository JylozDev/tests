namespace Tripolygon.UModelerX.Runtime;

[Priority(60)]
[UMPropertyGroup]
[UMXModifier(DocumentUrl = "modeling/mirror-modifier")]
public class MirrorModifier : OperatorModifier
{
	internal struct Properties
	{
		public MirrorAxis mirrorAxis; //Field offset: 0x0
		public bool flip; //Field offset: 0x4
		[Range(0, 360)]
		public int angle; //Field offset: 0x8
		public float distance; //Field offset: 0xC
		public bool displayOverlayInSourceMesh; //Field offset: 0x10
		public MirrorOriginType mirrorOriginType; //Field offset: 0x14

	}

	private MirrorPickingMesh pickingMesh; //Field offset: 0xD8
	public EdElemSelection mirrorSelection; //Field offset: 0xE0
	[SerializeField]
	public bool mirrorInit; //Field offset: 0xE8
	[SerializeField]
	public Vector3 mirrorPlaneInitCenter; //Field offset: 0xEC
	[SerializeField]
	public Vector3[] PlaneRect; //Field offset: 0xF8
	[SerializeField]
	public bool IsGrobal; //Field offset: 0x100
	public Properties properties; //Field offset: 0x104
	private EdMesh edOutMesh; //Field offset: 0x120

	[UMProperty(DisplayName = "Angle along Y", DefaultValue = 0)]
	[ValidationRange(0, 360)]
	public int Angle
	{
		 get { } //Length: 7
		 set { } //Length: 103
	}

	[AffectsSceneView]
	[UMProperty(DefaultValue = True)]
	public bool DisplayOverlayInSourceMesh
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	[UMProperty(DefaultValue = 0)]
	public float Distance
	{
		 get { } //Length: 9
		 set { } //Length: 105
	}

	[UMProperty(DefaultValue = False)]
	public bool Flip
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	[SelectionGridEditor(ColumnCount = 3)]
	[UMProperty(DefaultValue = MirrorAxis::X (0))]
	public MirrorAxis MirrorAxis
	{
		 get { } //Length: 7
		 set { } //Length: 103
	}

	public float MirrorDistance
	{
		 get { } //Length: 119
	}

	[AffectsSceneView]
	[SelectionGridEditor(ColumnCount = 2)]
	[UMProperty(DefaultValue = MirrorOriginType::Local (0))]
	public MirrorOriginType MirrorOriginType
	{
		 get { } //Length: 7
		 set { } //Length: 103
	}

	public PlaneEx MirrorPlane
	{
		 get { } //Length: 138
	}

	public Vector3 MirrorPlaneCenter
	{
		 get { } //Length: 162
	}

	public Vector3 MirrorPlaneNormal
	{
		 get { } //Length: 943
	}

	public MirrorPickingMesh PickingMesh
	{
		 get { } //Length: 8
	}

	public MirrorModifier() { }

	protected virtual void AdditionalCheck(ref EdBuildHint hint) { }

	public AABB CalculateBoundBox() { }

	public int get_Angle() { }

	public bool get_DisplayOverlayInSourceMesh() { }

	public float get_Distance() { }

	public bool get_Flip() { }

	public MirrorAxis get_MirrorAxis() { }

	public float get_MirrorDistance() { }

	public MirrorOriginType get_MirrorOriginType() { }

	public PlaneEx get_MirrorPlane() { }

	public Vector3 get_MirrorPlaneCenter() { }

	public Vector3 get_MirrorPlaneNormal() { }

	public MirrorPickingMesh get_PickingMesh() { }

	public virtual EditorMeshes GetEditorMeshes() { }

	public virtual EdElemSelection GetSelection() { }

	protected virtual void OnDisabled(EventArgs e) { }

	protected virtual void OnEnabled(EventArgs e) { }

	protected virtual void OnInitialize() { }

	protected virtual void OnPropertyChanged(PropertyChangedEventArgs e) { }

	protected virtual void OnRelease() { }

	private void OnTransform() { }

	protected virtual void OnTransformAllElement(Matrix4x4 applyMatrix4x4) { }

	public virtual EdMesh Operate(EdMesh inputMesh, ref bool bTopologyChanged, ref EdBuildHint hint) { }

	public virtual EdMesh Operate(EdMesh inputMesh, EdBuildHint hint) { }

	public void ResetAABB() { }

	public void set_Angle(int value) { }

	public void set_DisplayOverlayInSourceMesh(bool value) { }

	public void set_Distance(float value) { }

	public void set_Flip(bool value) { }

	public void set_MirrorAxis(MirrorAxis value) { }

	public void set_MirrorOriginType(MirrorOriginType value) { }

	private void UMXCommandService_Executed(object sender, UMXCommandExecutedEventArgs e) { }

	public void UpdateMirrorBuild() { }

	public void UpdateMirrorDistance() { }

	public void UpdateMirrorPlane(EdMesh inputMesh) { }

}

