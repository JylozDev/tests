namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct Vector4
{
	[Key(0)]
	public float x; //Field offset: 0x0
	[Key(1)]
	public float y; //Field offset: 0x4
	[Key(2)]
	public float z; //Field offset: 0x8
	[Key(3)]
	public float w; //Field offset: 0xC

	[SerializationConstructor]
	public Vector4(float x, float y, float z, float w) { }

	public Vector4(Vector4 vector) { }

	public static Vector4 op_Implicit(Vector4 v) { }

	public static Vector4 op_Implicit(Vector4 v) { }

}

