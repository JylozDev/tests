namespace Sentry.Ben.BlockingDetector;

[Nullable(0)]
[NullableContext(1)]
internal class BlockingMonitor : IBlockingMonitor
{
	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<String, Boolean> <0>__ShouldSkipFrame; //Field offset: 0x0

	}

	private readonly Func<IHub> _getHub; //Field offset: 0x10
	private readonly SentryOptions _options; //Field offset: 0x18
	internal readonly IRecursionTracker _recursionTracker; //Field offset: 0x20

	public BlockingMonitor(Func<IHub> getHub, SentryOptions options) { }

	internal BlockingMonitor(Func<IHub> getHub, SentryOptions options, IRecursionTracker recursionTracker) { }

	public override void BlockingEnd() { }

	public override void BlockingStart(DetectionSource detectionSource) { }

	[NullableContext(2)]
	private static bool ShouldSkipFrame(string frameInfo) { }

}

