namespace Sentry.Ben.BlockingDetector;

internal interface IBlockingMonitor
{

	public void BlockingEnd() { }

	public void BlockingStart(DetectionSource detectionSource) { }

}

