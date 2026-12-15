namespace ZstdNet;

public class CompressionOptions : IDisposable
{
	public const int DefaultCompressionLevel = 3; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly CompressionOptions <Default>k__BackingField; //Field offset: 0x0
	public readonly int CompressionLevel; //Field offset: 0x10
	public readonly Byte[] Dictionary; //Field offset: 0x18
	public readonly IReadOnlyDictionary<ZSTD_cParameter, Int32> AdvancedParams; //Field offset: 0x20
	internal IntPtr Cdict; //Field offset: 0x28

	public static CompressionOptions Default
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	public static int MaxCompressionLevel
	{
		 get { } //Length: 104
	}

	public static int MinCompressionLevel
	{
		 get { } //Length: 104
	}

	private static CompressionOptions() { }

	public CompressionOptions(int compressionLevel) { }

	public CompressionOptions(Byte[] dict, int compressionLevel = 3) { }

	public CompressionOptions(Byte[] dict, IReadOnlyDictionary<ZSTD_cParameter, Int32> advancedParams, int compressionLevel = 3) { }

	internal void ApplyCompressionParams(IntPtr cctx) { }

	public override void Dispose() { }

	private void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	[CompilerGenerated]
	public static CompressionOptions get_Default() { }

	public static int get_MaxCompressionLevel() { }

	public static int get_MinCompressionLevel() { }

}

