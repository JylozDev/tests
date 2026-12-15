namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct Color32
{
	[Key(0)]
	public byte r; //Field offset: 0x0
	[Key(1)]
	public byte g; //Field offset: 0x1
	[Key(2)]
	public byte b; //Field offset: 0x2
	[Key(3)]
	public byte a; //Field offset: 0x3

	public Color32(byte r, byte g, byte b, byte a) { }

	public static Color32 op_Implicit(Color c) { }

	public static Color op_Implicit(Color32 c) { }

	public static Color32 op_Implicit(Color32 c) { }

	public static Color32 op_Implicit(Color32 c) { }

}

