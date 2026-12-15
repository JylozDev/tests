namespace UnityEngine.Splines.ExtrusionShapes;

public sealed class Square : IExtrudeShape
{
	private static readonly float2[] k_Sides; //Field offset: 0x0

	public override int SideCount
	{
		 get { } //Length: 6
	}

	private static Square() { }

	public Square() { }

	public override int get_SideCount() { }

	public override float2 GetPosition(float t, int index) { }

}

