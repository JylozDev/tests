namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class GarbageCollectionMonitor
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		[Nullable(0)]
		public Action onGarbageCollected; //Field offset: 0x10
		public CancellationToken cancellationToken; //Field offset: 0x18
		[Nullable(0)]
		public IGCImplementation gc; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		internal void <Start>b__0() { }

	}

	private const int MaxGenerationThreshold = 10; //Field offset: 0x0
	private const int LargeObjectHeapThreshold = 10; //Field offset: 0x0

	public GarbageCollectionMonitor() { }

	private static void MonitorGarbageCollection(Action onGarbageCollected, CancellationToken cancellationToken, IGCImplementation gc = null) { }

	public static Task Start(Action onGarbageCollected, CancellationToken cancellationToken, IGCImplementation gc = null) { }

}

