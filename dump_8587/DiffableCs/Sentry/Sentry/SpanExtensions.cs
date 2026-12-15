namespace Sentry;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SpanExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ISpan, DateTimeOffset> <>9__3_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<ISpan, Boolean> <>9__3_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal DateTimeOffset <GetDbParentSpan>b__3_0(ISpan x) { }

		[NullableContext(0)]
		internal bool <GetDbParentSpan>b__3_1(ISpan s) { }

	}


	[Extension]
	internal static ISpan GetDbParentSpan(ISpan span) { }

	[Extension]
	public static ITransactionTracer GetTransaction(ISpan span) { }

	[Extension]
	public static ISpan StartChild(ISpan span, string operation, string description) { }

	[Extension]
	internal static ISpan StartChild(ISpan span, SpanContext context) { }

}

