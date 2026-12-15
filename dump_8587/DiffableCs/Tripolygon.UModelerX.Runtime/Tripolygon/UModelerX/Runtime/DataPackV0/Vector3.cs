namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct Vector3
{
	[Key(0)]
	public float x; //Field offset: 0x0
	[Key(1)]
	public float y; //Field offset: 0x4
	[Key(2)]
	public float z; //Field offset: 0x8

	[SerializationConstructor]
	public Vector3(float x, float y, float z) { }

	public Vector3(Vector3 vector) { }

	public static Vector3[] Convert(Vector3[] v) { }

	public static Vector3[] Convert(Vector3[] v) { }

	public static Vector3 op_Implicit(Vector3 v) { }

	public static Vector3 op_Implicit(Vector3 v) { }

	public static Vector3 op_Multiply(Vector3 a, float d) { }

}

