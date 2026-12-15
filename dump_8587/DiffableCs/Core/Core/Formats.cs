namespace Core;

public static class Formats
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		[NullableContext(1)]
		internal IStream <.cctor>b__6_0(IBufferWriter<Byte> buffer) { }

	}

	[CompilerGenerated]
	private static readonly IFormat <MessagePack>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly IFormat <Json>k__BackingField; //Field offset: 0x8

	public static IFormat Json
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static IFormat MessagePack
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	private static Formats() { }

	[CompilerGenerated]
	public static IFormat get_Json() { }

	[CompilerGenerated]
	public static IFormat get_MessagePack() { }

}

