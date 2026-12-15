namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct Matrix4x4DataPack
{
	[Key(0)]
	public float m00; //Field offset: 0x0
	[Key(1)]
	public float m01; //Field offset: 0x4
	[Key(2)]
	public float m02; //Field offset: 0x8
	[Key(3)]
	public float m03; //Field offset: 0xC
	[Key(4)]
	public float m10; //Field offset: 0x10
	[Key(5)]
	public float m11; //Field offset: 0x14
	[Key(6)]
	public float m12; //Field offset: 0x18
	[Key(7)]
	public float m13; //Field offset: 0x1C
	[Key(8)]
	public float m20; //Field offset: 0x20
	[Key(9)]
	public float m21; //Field offset: 0x24
	[Key(10)]
	public float m22; //Field offset: 0x28
	[Key(11)]
	public float m23; //Field offset: 0x2C
	[Key(12)]
	public float m30; //Field offset: 0x30
	[Key(13)]
	public float m31; //Field offset: 0x34
	[Key(14)]
	public float m32; //Field offset: 0x38
	[Key(15)]
	public float m33; //Field offset: 0x3C

	public static Matrix4x4DataPack FromUnity(Matrix4x4 m) { }

	public Matrix4x4 ToUnity() { }

}

