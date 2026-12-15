namespace Tripolygon.UModelerX.Runtime.MessagePack;

internal struct Float32Bits
{
	public readonly float Value; //Field offset: 0x0
	public readonly byte Byte0; //Field offset: 0x0
	public readonly byte Byte1; //Field offset: 0x1
	public readonly byte Byte2; //Field offset: 0x2
	public readonly byte Byte3; //Field offset: 0x3

	public Float32Bits(float value) { }

	public Float32Bits(Byte[] bigEndianBytes, int offset) { }

}

