namespace Tripolygon.UModelerX.Runtime;

public struct UMXCommandContext : IServiceProvider
{
	[CompilerGenerated]
	private bool <IsRedoing>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ICommand <Root>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Application <Application>k__BackingField; //Field offset: 0x10

	public Application Application
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsRedoing
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public ICommand Root
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Application get_Application() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsRedoing() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ICommand get_Root() { }

	public override object GetService(Type serviceType) { }

	[CompilerGenerated]
	public void set_Application(Application value) { }

	[CompilerGenerated]
	public void set_IsRedoing(bool value) { }

	[CompilerGenerated]
	public void set_Root(ICommand value) { }

}

