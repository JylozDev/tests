namespace Tripolygon.UModelerX.Runtime.MessagePack;

internal struct Float64Bits
{
	public readonly double Value; //Field offset: 0x0
	public readonly byte Byte0; //Field offset: 0x0
	public readonly byte Byte1; //Field offset: 0x1
	public readonly byte Byte2; //Field offset: 0x2
	public readonly byte Byte3; //Field offset: 0x3
	public readonly byte Byte4; //Field offset: 0x4
	public readonly byte Byte5; //Field offset: 0x5
	public readonly byte Byte6; //Field offset: 0x6
	public readonly byte Byte7; //Field offset: 0x7

	public Float64Bits(double value) { }

	public Float64Bits(Byte[] bigEndianBytes, int offset) { }

}

