namespace DevToDev.Core.External.Tools.Inject;

internal abstract class InjectModule : IInjectModule
{
	[CompilerGenerated]
	private IBindingRoot <BindingRoot>k__BackingField; //Field offset: 0x10

	protected private IBindingRoot BindingRoot
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Name
	{
		 get { } //Length: 48
	}

	protected InjectModule() { }

	public override IBindingToSyntax<T> Bind(string key = null) { }

	[CompilerGenerated]
	protected private IBindingRoot get_BindingRoot() { }

	public override string get_Name() { }

	public abstract void Load() { }

	public override void OnLoad(IBindingRoot bindingRoot) { }

	[CompilerGenerated]
	private void set_BindingRoot(IBindingRoot value) { }

}

