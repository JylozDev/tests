namespace DevToDev.Analytics.Providers;

internal class DisplayProvider : IDisplayProvider
{
	private enum SystemMetric : int
	{
		VirtualScreenWidth = 78,
		VirtualScreenHeight = 79,
	}


	public DisplayProvider() { }

	public override Task<Double> GetDisplayDiagonal() { }

	public override Task<Int64> GetDisplayHeightInPixels() { }

	public override Task<Int64> GetDisplayPpi() { }

	public override Task<Int64> GetDisplayWidthInPixels() { }

	private static int GetSystemMetrics(SystemMetric metric) { }

}

