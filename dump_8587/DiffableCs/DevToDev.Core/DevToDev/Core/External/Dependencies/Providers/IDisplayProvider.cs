namespace DevToDev.Core.External.Dependencies.Providers;

internal interface IDisplayProvider
{

	public Task<Double> GetDisplayDiagonal() { }

	public Task<Int64> GetDisplayHeightInPixels() { }

	public Task<Int64> GetDisplayPpi() { }

	public Task<Int64> GetDisplayWidthInPixels() { }

}

