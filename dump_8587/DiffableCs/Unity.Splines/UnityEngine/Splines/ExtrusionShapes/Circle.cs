namespace UnityEngine.Splines.ExtrusionShapes;

public sealed class Circle : IExtrudeShape
{
	[Min(2)]
	[SerializeField]
	private int m_Sides; //Field offset: 0x10
	private float m_Rads; //Field offset: 0x14

	public override int SideCount
	{
		 get { } //Length: 95
		 set { } //Length: 4
	}

	public Circle() { }

	public override int get_SideCount() { }

	public override float2 GetPosition(float t, int index) { }

	public void set_SideCount(int value) { }

	public override void Setup(ISpline path, int segmentCount) { }

}

