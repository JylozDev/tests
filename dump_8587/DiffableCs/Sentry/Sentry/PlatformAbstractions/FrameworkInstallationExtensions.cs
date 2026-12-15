namespace Sentry.PlatformAbstractions;

[Extension]
internal static class FrameworkInstallationExtensions
{

	[Extension]
	[NullableContext(2)]
	internal static string GetVersionNumber(FrameworkInstallation frameworkInstall) { }

}

