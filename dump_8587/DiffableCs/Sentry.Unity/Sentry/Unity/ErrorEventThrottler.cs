namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
internal class ErrorEventThrottler : IThrottler
{
	[IsReadOnly]
	[NullableContext(0)]
	private struct LruEntry
	{
		public readonly int Hash; //Field offset: 0x0
		public readonly DateTimeOffset Timestamp; //Field offset: 0x8

		public LruEntry(int hash, DateTimeOffset timestamp) { }

	}

	private readonly Dictionary<Int32, LinkedListNode`1<LruEntry>> _cache; //Field offset: 0x10
	private readonly LinkedList<LruEntry> _accessOrder; //Field offset: 0x18
	private readonly object _lock; //Field offset: 0x20
	private readonly int _maxBufferSize; //Field offset: 0x28
	private readonly TimeSpan _dedupeWindow; //Field offset: 0x30

	public ErrorEventThrottler(TimeSpan dedupeWindow, int maxBufferSize = 100) { }

	private static int ComputeExceptionHash(Exception exception) { }

	private static int ComputeHash(string message, string stackTrace) { }

	private static int ComputeStackTraceHash(string stackTrace, int maxLength) { }

	private void EvictOldest() { }

	public override bool ShouldCaptureBreadcrumb(string message, LogType logType) { }

	private bool ShouldCaptureByHash(int hash) { }

	public override bool ShouldCaptureEvent(string message, string stackTrace, LogType logType) { }

	public override bool ShouldCaptureException(Exception exception) { }

	public override bool ShouldCaptureStructuredLog(string message, LogType logType) { }

}

