namespace Sentry.Ben.BlockingDetector;

[Nullable(0)]
[NullableContext(1)]
internal class TaskBlockingListener : EventListener
{
	internal static readonly Guid s_tplGuid; //Field offset: 0x0
	private readonly IBlockingMonitor _monitor; //Field offset: 0x10
	private readonly ITaskBlockingListenerState _state; //Field offset: 0x18

	internal static StaticTaskBlockingListenerState DefaultState
	{
		internal get { } //Length: 167
	}

	private static Lazy<StaticTaskBlockingListenerState> LazyDefaultState
	{
		private get { } //Length: 85
	}

	private static TaskBlockingListener() { }

	public TaskBlockingListener(IBlockingMonitor monitor) { }

	internal TaskBlockingListener(IBlockingMonitor monitor, ITaskBlockingListenerState state) { }

	[NullableContext(2)]
	internal void DoHandleEvent(int eventId, ReadOnlyCollection<Object> payload) { }

	internal static StaticTaskBlockingListenerState get_DefaultState() { }

	private static Lazy<StaticTaskBlockingListenerState> get_LazyDefaultState() { }

	protected virtual void OnEventSourceCreated(EventSource eventSource) { }

	protected virtual void OnEventWritten(EventWrittenEventArgs eventData) { }

}

