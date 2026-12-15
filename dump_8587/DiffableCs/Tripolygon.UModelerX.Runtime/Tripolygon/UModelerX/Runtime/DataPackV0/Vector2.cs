namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct Vector2
{
	[Key(0)]
	public float x; //Field offset: 0x0
	[Key(1)]
	public float y; //Field offset: 0x4

	[SerializationConstructor]
	public Vector2(float x, float y) { }

	public Vector2(Vector2 vector) { }

	public static Vector2[] Convert(Vector2[] v) { }

	public static Vector2[] Convert(Vector2[] v) { }

	public static Vector2 op_Implicit(Vector2 v) { }

	public static Vector2 op_Implicit(Vector2 v) { }

}

