namespace DevToDev.Core.External.Tools.Compression;

internal interface ICompressor
{

	public Byte[] Compress(Byte[] byteArray, int compressionLevel) { }

	public Byte[] Decompress(Byte[] byteArray) { }

}

