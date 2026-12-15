namespace Sentry.Ben.BlockingDetector;

internal enum DetectionSource : int
{
	SynchronizationContext = 0,
	EventListener = 1,
}

