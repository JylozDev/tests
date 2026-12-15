namespace Tripolygon.UModelerX.Runtime;

[Priority(110)]
[UMPropertyGroup]
[UMXModifier]
public class RadialArrayModifier : OperatorModifier
{
	internal enum ERotateAxis : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	internal struct Properties
	{
		public ERotateAxis rotateAxis; //Field offset: 0x0
		public LengthType lengthType; //Field offset: 0x4
		public Vector3 normalizedDirection; //Field offset: 0x8
		public int batchCount; //Field offset: 0x14
		public float offset; //Field offset: 0x18
		public float angle; //Field offset: 0x1C
		public bool reverseRotation; //Field offset: 0x20
		public bool rotationConstraints; //Field offset: 0x21

	}

	private Vector3[] AxisVectors; //Field offset: 0xD8
	private Color[] AxisColors; //Field offset: 0xE0
	public Properties properties; //Field offset: 0xE8
	public Vector3 pivot; //Field offset: 0x10C
	private EdMesh edOutMesh; //Field offset: 0x118

	[UMProperty(DefaultValue = 360)]
	[ValidationRange(0, 360)]
	public float Angle
	{
		 get { } //Length: 9
		 set { } //Length: 105
	}

	[BaseEditor]
	[UMProperty(DefaultValue = 2)]
	[ValidationRange(2, 1000)]
	public int BatchCount
	{
		 get { } //Length: 7
		 set { } //Length: 103
	}

	public Color CurrentAxisColor
	{
		 get { } //Length: 63
	}

	public Vector3 CurrentAxisVector
	{
		 get { } //Length: 76
	}

	public Color CurrentRIghtColor
	{
		 get { } //Length: 90
	}

	public Vector3 CurrentRightVector
	{
		 get { } //Length: 99
	}

	[UMProperty(DisplayName = "Angle Type", DefaultValue = LengthType::Total (0))]
	public LengthType LengthType
	{
		 get { } //Length: 7
		 set { } //Length: 103
	}

	public Vector3 NormalizedDirection
	{
		 get { } //Length: 25
		 set { } //Length: 123
	}

	[UMProperty(DefaultValue = 0)]
	public float Offset
	{
		 get { } //Length: 9
		 set { } //Length: 105
	}

	[UMProperty(DefaultValue = False)]
	public bool ReverseRotation
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	[SelectionGridEditor(ColumnCount = 3)]
	[UMProperty(DefaultValue = ERotateAxis::X (0))]
	public ERotateAxis RotateAxis
	{
		 get { } //Length: 7
		 set { } //Length: 103
	}

	[UMProperty(DefaultValue = True)]
	public bool RotationConstraints
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	public RadialArrayModifier() { }

	protected virtual void AdditionalCheck(ref EdBuildHint hint) { }

	public float get_Angle() { }

	public int get_BatchCount() { }

	public Color get_CurrentAxisColor() { }

	public Vector3 get_CurrentAxisVector() { }

	public Color get_CurrentRIghtColor() { }

	public Vector3 get_CurrentRightVector() { }

	public LengthType get_LengthType() { }

	public Vector3 get_NormalizedDirection() { }

	public float get_Offset() { }

	public bool get_ReverseRotation() { }

	public ERotateAxis get_RotateAxis() { }

	public bool get_RotationConstraints() { }

	protected virtual void OnPropertyChanged(PropertyChangedEventArgs e) { }

	public virtual EdMesh Operate(EdMesh inputMesh, EdBuildHint hint) { }

	public virtual EdMesh Operate(EdMesh inputMesh, ref bool bTopologyChanged, ref EdBuildHint hint) { }

	public void set_Angle(float value) { }

	public void set_BatchCount(int value) { }

	public void set_LengthType(LengthType value) { }

	public void set_NormalizedDirection(Vector3 value) { }

	public void set_Offset(float value) { }

	public void set_ReverseRotation(bool value) { }

	public void set_RotateAxis(ERotateAxis value) { }

	public void set_RotationConstraints(bool value) { }

}

