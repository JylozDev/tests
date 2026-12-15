namespace Sentry.Unity.Protocol;

[Nullable(0)]
[NullableContext(2)]
public sealed class Unity : ISentryJsonSerializable
{
	[Nullable(1)]
	public const string Type = "unity"; //Field offset: 0x0
	[CompilerGenerated]
	private string <EditorVersion>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <InstallMode>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Nullable<Boolean> <IsMainThread>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <CopyTextureSupport>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <RenderingThreadingMode>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <TargetFrameRate>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <ActiveSceneName>k__BackingField; //Field offset: 0x40

	public string ActiveSceneName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string CopyTextureSupport
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string EditorVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string InstallMode
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<Boolean> IsMainThread
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public string RenderingThreadingMode
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string TargetFrameRate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Unity() { }

	[NullableContext(1)]
	internal Unity Clone() { }

	[NullableContext(1)]
	public static Unity FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_ActiveSceneName() { }

	[CompilerGenerated]
	public string get_CopyTextureSupport() { }

	[CompilerGenerated]
	public string get_EditorVersion() { }

	[CompilerGenerated]
	public string get_InstallMode() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_IsMainThread() { }

	[CompilerGenerated]
	public string get_RenderingThreadingMode() { }

	[CompilerGenerated]
	public string get_TargetFrameRate() { }

	[CompilerGenerated]
	public void set_ActiveSceneName(string value) { }

	[CompilerGenerated]
	public void set_CopyTextureSupport(string value) { }

	[CompilerGenerated]
	public void set_EditorVersion(string value) { }

	[CompilerGenerated]
	public void set_InstallMode(string value) { }

	[CompilerGenerated]
	public void set_IsMainThread(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_RenderingThreadingMode(string value) { }

	[CompilerGenerated]
	public void set_TargetFrameRate(string value) { }

	[NullableContext(1)]
	public string ToJsonString(IDiagnosticLogger logger = null) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

