namespace Sentry.Unity;

internal static class SentryInitialization
{

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void Init() { }

	private static void SetUpPlatformServices() { }

}

