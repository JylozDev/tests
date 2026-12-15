namespace Tripolygon.UModelerX.Runtime;

[Priority(10)]
[UMPropertyGroup]
[UMXModifier(DocumentUrl = "modeling/bend-modifier")]
public class BendModifier : OperatorModifier
{
	internal enum EBendAxis : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	internal struct Properties
	{
		public float Angle; //Field offset: 0x0
		public float Direction; //Field offset: 0x4
		public EBendAxis BendAxis; //Field offset: 0x8
		public bool LimitEffect; //Field offset: 0xC
		public float UpperLimit; //Field offset: 0x10
		public float LowerLimit; //Field offset: 0x14
		public Vector3 Pivot; //Field offset: 0x18

	}

	public Properties properties; //Field offset: 0xD8

	[UMProperty(DefaultValue = 0)]
	public float Angle
	{
		 get { } //Length: 9
		 set { } //Length: 105
	}

	[SelectionGridEditor(ColumnCount = 3)]
	[UMProperty(DefaultValue = EBendAxis::Y (1))]
	public EBendAxis BendAxis
	{
		 get { } //Length: 7
		 set { } //Length: 103
	}

	[UMProperty(DefaultValue = 0)]
	public float Direction
	{
		 get { } //Length: 9
		 set { } //Length: 105
	}

	[UMProperty(DefaultValue = False)]
	public bool LimitEffect
	{
		 get { } //Length: 8
		 set { } //Length: 105
	}

	[UMProperty(DefaultValue = 0)]
	public float LowerLimit
	{
		 get { } //Length: 9
		 set { } //Length: 105
	}

	[UMProperty(DefaultValue = "0, 0, 0")]
	public Vector3 Pivot
	{
		 get { } //Length: 25
		 set { } //Length: 123
	}

	[UMProperty(DefaultValue = 0)]
	public float UpperLimit
	{
		 get { } //Length: 9
		 set { } //Length: 105
	}

	public BendModifier() { }

	protected virtual void AdditionalCheck(ref EdBuildHint hint) { }

	public float get_Angle() { }

	public EBendAxis get_BendAxis() { }

	public float get_Direction() { }

	public bool get_LimitEffect() { }

	public float get_LowerLimit() { }

	public Vector3 get_Pivot() { }

	public float get_UpperLimit() { }

	[DependencyProperty("Angle")]
	[DependencyProperty("Direction")]
	[DependencyProperty("BendAxis")]
	[DependencyProperty("LimitEffect")]
	[DependencyProperty("UpperLimit")]
	[DependencyProperty("LowerLimit")]
	[DependencyProperty("Pivot")]
	[SupressWarning]
	private void InvokeBuild() { }

	public virtual EdMesh Operate(EdMesh inputMesh, ref bool bTopologyChanged, ref EdBuildHint hint) { }

	public virtual EdMesh Operate(EdMesh inputMesh, EdBuildHint hint) { }

	public void set_Angle(float value) { }

	public void set_BendAxis(EBendAxis value) { }

	public void set_Direction(float value) { }

	public void set_LimitEffect(bool value) { }

	public void set_LowerLimit(float value) { }

	public void set_Pivot(Vector3 value) { }

	public void set_UpperLimit(float value) { }

}

