namespace Framework.Network.Compression;

[Nullable(0)]
[NullableContext(1)]
public abstract class Compression
{
	[CompilerGenerated]
	private static readonly Compression <None>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly Compression <RangeCoder>k__BackingField; //Field offset: 0x8

	public static Compression None
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	public static Compression RangeCoder
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static Compression() { }

	 Compression() { }

	public abstract void ApplyTo(Host host) { }

	public static Compression Custom(ICodec codec) { }

	[CompilerGenerated]
	public static Compression get_None() { }

	[CompilerGenerated]
	public static Compression get_RangeCoder() { }

}

