namespace Framework.Utility.ProfilerContext;

[Nullable(0)]
[NullableContext(1)]
public class ProfilerContext : IEquatable<ProfilerContext>
{
	[CompilerGenerated]
	private readonly IProfilerConsumer <Consumer>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsEnabled>k__BackingField; //Field offset: 0x18

	public IProfilerConsumer Consumer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public bool IsEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProfilerContext(IProfilerConsumer Consumer, bool IsEnabled) { }

	[CompilerGenerated]
	protected ProfilerContext(ProfilerContext original) { }

	[CompilerGenerated]
	public override ProfilerContext <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IProfilerConsumer Consumer, out bool IsEnabled) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ProfilerContext other) { }

	[CompilerGenerated]
	public IProfilerConsumer get_Consumer() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public bool get_IsEnabled() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ProfilerContext left, ProfilerContext right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ProfilerContext left, ProfilerContext right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Consumer(IProfilerConsumer value) { }

	[CompilerGenerated]
	public void set_IsEnabled(bool value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

