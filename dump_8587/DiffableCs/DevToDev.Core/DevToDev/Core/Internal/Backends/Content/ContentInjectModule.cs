namespace DevToDev.Core.Internal.Backends.Content;

internal sealed class ContentInjectModule : InjectModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResolutionRoot, JsonParser> <>9__0_0; //Field offset: 0x8
		public static Func<IResolutionRoot, ZstdCompressor> <>9__0_1; //Field offset: 0x10
		public static Func<IResolutionRoot, ContentBuilder> <>9__0_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal JsonParser <Load>b__0_0(IResolutionRoot kernel) { }

		internal ZstdCompressor <Load>b__0_1(IResolutionRoot kernel) { }

		internal ContentBuilder <Load>b__0_2(IResolutionRoot kernel) { }

	}


	public ContentInjectModule() { }

	public virtual void Load() { }

}

