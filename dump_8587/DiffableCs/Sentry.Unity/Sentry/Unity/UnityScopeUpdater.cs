namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
internal class UnityScopeUpdater
{
	private readonly SentryUnityOptions _options; //Field offset: 0x10
	private readonly IApplication _application; //Field offset: 0x18

	public UnityScopeUpdater(SentryUnityOptions options, IApplication application) { }

	public void ConfigureScope(Scope scope) { }

	private void PopulateApp(App app) { }

	private void PopulateDevice(Device device) { }

	private void PopulateGpu(Gpu gpu) { }

	private void PopulateOperatingSystem(OperatingSystem operatingSystemContext) { }

	private static void PopulateSdk(SdkVersion sdk) { }

	private void PopulateUnity(Unity unity) { }

	private void PopulateUser(Scope scope) { }

}

