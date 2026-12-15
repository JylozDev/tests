namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

internal struct GuidBits
{
	private static Byte[] byteToHexStringHigh; //Field offset: 0x0
	private static Byte[] byteToHexStringLow; //Field offset: 0x8
	public readonly Guid Value; //Field offset: 0x0
	public readonly byte Byte0; //Field offset: 0x0
	public readonly byte Byte1; //Field offset: 0x1
	public readonly byte Byte2; //Field offset: 0x2
	public readonly byte Byte3; //Field offset: 0x3
	public readonly byte Byte4; //Field offset: 0x4
	public readonly byte Byte5; //Field offset: 0x5
	public readonly byte Byte6; //Field offset: 0x6
	public readonly byte Byte7; //Field offset: 0x7
	public readonly byte Byte8; //Field offset: 0x8
	public readonly byte Byte9; //Field offset: 0x9
	public readonly byte Byte10; //Field offset: 0xA
	public readonly byte Byte11; //Field offset: 0xB
	public readonly byte Byte12; //Field offset: 0xC
	public readonly byte Byte13; //Field offset: 0xD
	public readonly byte Byte14; //Field offset: 0xE
	public readonly byte Byte15; //Field offset: 0xF

	private static GuidBits() { }

	public GuidBits(ref Guid value) { }

	public GuidBits(ArraySegment<Byte> utf8string) { }

	private static byte Parse(Byte[] bytes, int highOffset) { }

	private static byte SwitchParse(byte b) { }

	public void Write(Byte[] buffer, int offset) { }

}

