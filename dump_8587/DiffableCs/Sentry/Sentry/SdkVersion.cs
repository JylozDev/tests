namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public sealed class SdkVersion : ISentryJsonSerializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JsonElement, String> <>9__25_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal SdkVersion <.cctor>b__27_0() { }

		[NullableContext(0)]
		internal string <FromJson>b__25_0(JsonElement element) { }

	}

	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, SentryPackage> <0>__FromJson; //Field offset: 0x0

	}

	private static readonly Lazy<SdkVersion> InstanceLazy; //Field offset: 0x0
	[CompilerGenerated]
	private ConcurrentBagLite<SentryPackage> <InternalPackages>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ConcurrentBagLite<String> <Integrations>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	private string <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Nullable(2)]
	private string <Version>k__BackingField; //Field offset: 0x28

	internal static SdkVersion Instance
	{
		internal get { } //Length: 111
	}

	internal ConcurrentBagLite<String> Integrations
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal ConcurrentBagLite<SentryPackage> InternalPackages
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	[Nullable(2)]
	public string Name
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[EditorBrowsable(EditorBrowsableState::Never (1))]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	public IEnumerable<SentryPackage> Packages
	{
		 get { } //Length: 5
	}

	[Nullable(2)]
	public string Version
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[EditorBrowsable(EditorBrowsableState::Never (1))]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	private static SdkVersion() { }

	public SdkVersion() { }

	public void AddIntegration(string integration) { }

	internal void AddPackage(SentryPackage package) { }

	public void AddPackage(string name, string version) { }

	public static SdkVersion FromJson(JsonElement json) { }

	internal static SdkVersion get_Instance() { }

	[CompilerGenerated]
	internal ConcurrentBagLite<String> get_Integrations() { }

	[CompilerGenerated]
	internal ConcurrentBagLite<SentryPackage> get_InternalPackages() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Name() { }

	public IEnumerable<SentryPackage> get_Packages() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Version() { }

	[CompilerGenerated]
	internal void set_Integrations(ConcurrentBagLite<String> value) { }

	[CompilerGenerated]
	internal void set_InternalPackages(ConcurrentBagLite<SentryPackage> value) { }

	[CompilerGenerated]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public void set_Name(string value) { }

	[CompilerGenerated]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public void set_Version(string value) { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

