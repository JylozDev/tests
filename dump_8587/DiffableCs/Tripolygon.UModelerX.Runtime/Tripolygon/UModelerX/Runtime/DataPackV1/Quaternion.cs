namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct Quaternion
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
	public Quaternion(float x, float y, float z, float w) { }

	public Quaternion(Quaternion quaternion) { }

	public static Quaternion op_Implicit(Quaternion v) { }

	public static Quaternion op_Implicit(Quaternion v) { }

}

