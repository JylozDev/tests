namespace Tripolygon.UModelerX.Runtime;

[Priority(100)]
[UMPropertyGroup]
[UMXModifier]
public class LinearArrayModifier : OperatorModifier
{
	internal struct Properties
	{
		public LengthType lengthType; //Field offset: 0x0
		public int batchCount; //Field offset: 0x4
		public Vector3 direction; //Field offset: 0x8
		public float length; //Field offset: 0x14

	}

	private PatternType controlType; //Field offset: 0xD8
	public Properties properties; //Field offset: 0xDC
	private EdMesh edOutMesh; //Field offset: 0xF8
	public Vector3 point; //Field offset: 0x100

	[BaseEditor]
	[UMProperty(DisplayName = "Batch Count", DefaultValue = 2)]
	[ValidationRange(2, 1000)]
	public int BatchCount
	{
		 get { } //Length: 7
		 set { } //Length: 103
	}

	[DependencyProperty("Offset")]
	[UMProperty(DefaultValue = "0.0, 0.0, 0.0", Category = "Directional")]
	public Vector3 Direction
	{
		 get { } //Length: 25
		 set { } //Length: 229
	}

	[BaseEditor]
	[DependencyProperty("Offset")]
	[UMProperty(DefaultValue = 0, Category = "Directional")]
	[ValidationRange(0.01, 1000)]
	public float Length
	{
		 get { } //Length: 9
		 set { } //Length: 105
	}

	[UMProperty(DisplayName = "Length Type", DefaultValue = LengthType::Total (0))]
	public LengthType LengthType
	{
		 get { } //Length: 7
		 set { } //Length: 103
	}

	[UMProperty(DefaultValue = "0.0, 0.0, 0.0", Category = "Axis")]
	public Vector3 Offset
	{
		 get { } //Length: 69
		 set { } //Length: 207
	}

	[UMProperty(DisplayName = "Pattern", DefaultValue = PatternType::Axis (1))]
	public PatternType PatternType
	{
		 get { } //Length: 7
		 set { } //Length: 103
	}

	public LinearArrayModifier() { }

	protected virtual void AdditionalCheck(ref EdBuildHint hint) { }

	public int get_BatchCount() { }

	public Vector3 get_Direction() { }

	public float get_Length() { }

	public LengthType get_LengthType() { }

	public Vector3 get_Offset() { }

	public PatternType get_PatternType() { }

	protected virtual void OnPropertyChanged(PropertyChangedEventArgs e) { }

	public virtual EdMesh Operate(EdMesh inputMesh, EdBuildHint hint) { }

	public virtual EdMesh Operate(EdMesh inputMesh, ref bool bTopologyChanged, ref EdBuildHint hint) { }

	public void set_BatchCount(int value) { }

	public void set_Direction(Vector3 value) { }

	public void set_Length(float value) { }

	public void set_LengthType(LengthType value) { }

	public void set_Offset(Vector3 value) { }

	public void set_PatternType(PatternType value) { }

}

