namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
internal class UnityEventProcessor : ISentryEventProcessor, ISentryTransactionProcessor
{
	private readonly SentryUnityOptions _sentryOptions; //Field offset: 0x10
	private readonly ISentryUnityInfo _unityInfo; //Field offset: 0x18
	private readonly ISceneManager _sceneManager; //Field offset: 0x20
	private readonly IApplication _application; //Field offset: 0x28

	public UnityEventProcessor(SentryUnityOptions sentryOptions, ISentryUnityInfo unityInfo, IApplication application = null, ISceneManager sceneManager = null) { }

	private void PopulateApp(App app) { }

	private void PopulateDevice(Device device) { }

	private void PopulateSdkIntegrations(SdkVersion sdkVersion) { }

	private void PopulateUnity(Unity unity) { }

	public override SentryTransaction Process(SentryTransaction transaction) { }

	public override SentryEvent Process(SentryEvent event) { }

	private void SetEventContext(IEventLike sentryEvent) { }

}

