namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal abstract class BatchProcessor : IDisposable
{
	private readonly IHub _hub; //Field offset: 0x0
	private readonly IClientReportRecorder _clientReportRecorder; //Field offset: 0x0
	[Nullable(2)]
	private readonly IDiagnosticLogger _diagnosticLogger; //Field offset: 0x0
	private readonly BatchBuffer<TItem> _buffer1; //Field offset: 0x0
	private readonly BatchBuffer<TItem> _buffer2; //Field offset: 0x0
	private BatchBuffer<TItem> _activeBuffer; //Field offset: 0x0

	protected BatchProcessor`1(IHub hub, int batchCount, TimeSpan batchInterval, IClientReportRecorder clientReportRecorder, IDiagnosticLogger diagnosticLogger) { }

	protected abstract void CaptureEnvelope(IHub hub, TItem[] items) { }

	private void CaptureItems(BatchBuffer<TItem> buffer) { }

	public override void Dispose() { }

	internal void Enqueue(TItem item) { }

	internal void Flush() { }

	internal void OnIntervalElapsed() { }

	private void OnTimeoutExceeded(BatchBuffer<TItem> buffer) { }

	private void SwapActiveBuffer(BatchBuffer<TItem> currentActiveBuffer) { }

	private bool TryEnqueue(BatchBuffer<TItem> buffer, TItem item) { }

}

