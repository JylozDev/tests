namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(2)]
internal class SettingLocator
{
	[Nullable(1)]
	private readonly SentryOptions _options; //Field offset: 0x10
	[CompilerGenerated]
	private Assembly <AssemblyForAttributes>k__BackingField; //Field offset: 0x18

	public Assembly AssemblyForAttributes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[NullableContext(1)]
	public SettingLocator(SentryOptions options) { }

	[CompilerGenerated]
	public Assembly get_AssemblyForAttributes() { }

	[NullableContext(1)]
	public string GetDsn() { }

	[NullableContext(1)]
	public string GetEnvironment() { }

	public string GetEnvironment(bool useDefaultIfNotFound) { }

	[NullableContext(1)]
	public override string GetEnvironmentVariable(string variable) { }

	public string GetRelease() { }

	[CompilerGenerated]
	protected void set_AssemblyForAttributes(Assembly value) { }

}

