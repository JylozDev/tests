namespace Tripolygon.UModelerX.Runtime;

public class UMXCommandEventArgs : EventArgs
{
	[CompilerGenerated]
	private readonly ICommand <Command>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly object <CommandObject>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <CommandName>k__BackingField; //Field offset: 0x20

	public ICommand Command
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string CommandName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public object CommandObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UMXCommandEventArgs(object commandObject, string commandName) { }

	[CompilerGenerated]
	public ICommand get_Command() { }

	[CompilerGenerated]
	public string get_CommandName() { }

	[CompilerGenerated]
	public object get_CommandObject() { }

}

