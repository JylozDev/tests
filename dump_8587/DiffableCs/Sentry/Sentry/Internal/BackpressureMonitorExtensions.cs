namespace Sentry.Internal;

[Extension]
internal static class BackpressureMonitorExtensions
{

	[Extension]
	[NullableContext(2)]
	internal static double GetDownsampleFactor(BackpressureMonitor monitor) { }

}

