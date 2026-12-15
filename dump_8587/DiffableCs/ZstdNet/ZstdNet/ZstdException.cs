namespace ZstdNet;

public class ZstdException : Exception
{
	[CompilerGenerated]
	private readonly ZSTD_ErrorCode <Code>k__BackingField; //Field offset: 0x90

	public ZSTD_ErrorCode Code
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public ZstdException(ZSTD_ErrorCode code, string message) { }

	[CompilerGenerated]
	public ZSTD_ErrorCode get_Code() { }

}

