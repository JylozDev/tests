namespace UnityEngine.Splines.ExtrusionShapes;

public class SplineShape : IExtrudeShape
{
	internal enum Axis : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	[SerializeField]
	private SplineContainer m_Template; //Field offset: 0x10
	[SerializeField]
	[SplineIndex("m_Template")]
	private int m_SplineIndex; //Field offset: 0x18
	[Min(2)]
	[SerializeField]
	private int m_SideCount; //Field offset: 0x1C
	[SerializeField]
	[Tooltip("The axis of the template spline to be used when winding the vertices along the extruded mesh.")]
	public Axis m_Axis; //Field offset: 0x20

	public override int SideCount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public Spline Spline
	{
		 get { } //Length: 197
	}

	public SplineContainer SplineContainer
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public int SplineIndex
	{
		 get { } //Length: 4
		 set { } //Length: 13
	}

	public SplineShape() { }

	public override int get_SideCount() { }

	public Spline get_Spline() { }

	public SplineContainer get_SplineContainer() { }

	public int get_SplineIndex() { }

	public override float2 GetPosition(float t, int index) { }

	public void set_SideCount(int value) { }

	public void set_SplineContainer(SplineContainer value) { }

	public void set_SplineIndex(int value) { }

}

