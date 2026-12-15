//Type is in global namespace

[CreateAssetMenu(fileName = "Assets/Resources/Sentry/SentryRuntimeConfiguration.asset", menuName = "Sentry/SentryRuntimeConfiguration", order = 999)]
public class SentryRuntimeConfiguration : SentryOptionsConfiguration
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<SentryEvent, SentryEvent> <>9__0_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Breadcrumb, Breadcrumb> <>9__0_1; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<SentryLog, SentryLog> <>9__0_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(1)]
		internal SentryEvent <Configure>b__0_0(SentryEvent sentryEvent) { }

		[NullableContext(1)]
		internal Breadcrumb <Configure>b__0_1(Breadcrumb breadcrumb) { }

		[NullableContext(1)]
		internal SentryLog <Configure>b__0_2(SentryLog log) { }

	}


	public SentryRuntimeConfiguration() { }

	public virtual void Configure(SentryUnityOptions options) { }

}

