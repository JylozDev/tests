namespace ZstdNet;

public class DecompressionOptions : IDisposable
{
	public readonly Byte[] Dictionary; //Field offset: 0x10
	public readonly IReadOnlyDictionary<ZSTD_dParameter, Int32> AdvancedParams; //Field offset: 0x18
	internal IntPtr Ddict; //Field offset: 0x20

	public DecompressionOptions() { }

	public DecompressionOptions(Byte[] dict) { }

	public DecompressionOptions(Byte[] dict, IReadOnlyDictionary<ZSTD_dParameter, Int32> advancedParams) { }

	internal void ApplyDecompressionParams(IntPtr dctx) { }

	public override void Dispose() { }

	private void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

}

