namespace DevToDev.Core.External.Tools.Inject.Bindings;

internal interface IBinding
{

	public BindingScopes BindingScope
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public BindingTypes BindingType
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Func<IResolutionRoot, Object> Expression
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string Key
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Type TargetType
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public BindingScopes get_BindingScope() { }

	public BindingTypes get_BindingType() { }

	public Func<IResolutionRoot, Object> get_Expression() { }

	public string get_Key() { }

	public Type get_TargetType() { }

	public void Release() { }

	public object Resolve(IResolutionRoot resolutionRoot) { }

	public void set_BindingScope(BindingScopes value) { }

	public void set_BindingType(BindingTypes value) { }

	public void set_Expression(Func<IResolutionRoot, Object> value) { }

	public void set_Key(string value) { }

	public void set_TargetType(Type value) { }

}

