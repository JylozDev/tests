namespace Framework.Network.Compression;

[Nullable(0)]
[NullableContext(1)]
internal class CodecCompression : Compression
{
	private static readonly bool _lengthFirst; //Field offset: 0x0
	private static readonly int _dataIndex; //Field offset: 0x4
	private static readonly int _lengthIndex; //Field offset: 0x8
	private static readonly CompressCallback _compress; //Field offset: 0x10
	private static readonly DecompressCallback _decompress; //Field offset: 0x18
	private static readonly DestroyCallback _destroy; //Field offset: 0x20
	private readonly ICodec _codec; //Field offset: 0x10

	private static CodecCompression() { }

	public CodecCompression(ICodec codec) { }

	public virtual void ApplyTo(Host host) { }

	[MonoPInvokeCallback(typeof(CompressCallback))]
	private static UIntPtr OnCompress(IntPtr context, IntPtr inBuffers, UIntPtr inBufferCount, UIntPtr inLimit, IntPtr outData, UIntPtr outLimit) { }

	[MonoPInvokeCallback(typeof(DecompressCallback))]
	private static UIntPtr OnDecompress(IntPtr context, IntPtr inData, UIntPtr inLimit, IntPtr outData, UIntPtr outLimit) { }

	[MonoPInvokeCallback(typeof(DestroyCallback))]
	private static void OnDestroy(IntPtr context) { }

}

