namespace DevToDev.Core.External.Dependencies.Providers;

internal interface IApplicationProvider
{

	public string GetApplicationBuildVersion() { }

	public string GetApplicationVersion() { }

	public string GetBundle() { }

}

