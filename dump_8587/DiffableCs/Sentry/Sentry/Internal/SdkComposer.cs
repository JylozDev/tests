namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class SdkComposer
{
	private readonly SentryOptions _options; //Field offset: 0x10
	[Nullable(2)]
	private readonly BackpressureMonitor _backpressureMonitor; //Field offset: 0x18

	public SdkComposer(SentryOptions options, BackpressureMonitor backpressureMonitor) { }

	public IBackgroundWorker CreateBackgroundWorker() { }

	private ITransport CreateTransport() { }

}

