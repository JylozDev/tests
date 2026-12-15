namespace DevToDev.Core.External.Tools.Inject.Bindings;

internal sealed class Binding : IBinding
{
	private object instance; //Field offset: 0x10
	[CompilerGenerated]
	private string <Key>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Type <TargetType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private BindingTypes <BindingType>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private BindingScopes <BindingScope>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private Func<IResolutionRoot, Object> <Expression>k__BackingField; //Field offset: 0x30

	public override BindingScopes BindingScope
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override BindingTypes BindingType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override Func<IResolutionRoot, Object> Expression
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override string Key
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override Type TargetType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Binding(Type targetType, string key) { }

	[CompilerGenerated]
	public override BindingScopes get_BindingScope() { }

	[CompilerGenerated]
	public override BindingTypes get_BindingType() { }

	[CompilerGenerated]
	public override Func<IResolutionRoot, Object> get_Expression() { }

	[CompilerGenerated]
	public override string get_Key() { }

	[CompilerGenerated]
	public override Type get_TargetType() { }

	public override void Release() { }

	public override object Resolve(IResolutionRoot resolutionRoot) { }

	[CompilerGenerated]
	public override void set_BindingScope(BindingScopes value) { }

	[CompilerGenerated]
	public override void set_BindingType(BindingTypes value) { }

	[CompilerGenerated]
	public override void set_Expression(Func<IResolutionRoot, Object> value) { }

	[CompilerGenerated]
	public override void set_Key(string value) { }

	[CompilerGenerated]
	public override void set_TargetType(Type value) { }

}

