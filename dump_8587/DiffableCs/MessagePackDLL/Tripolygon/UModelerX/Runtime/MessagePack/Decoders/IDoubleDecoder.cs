namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IDoubleDecoder
{

	public double Read(Byte[] bytes, int offset, out int readSize) { }

}

