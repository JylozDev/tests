namespace TalkSystem.TalkSystem.Runtime;

public abstract class RuntimeNode
{
	[CompilerGenerated]
	[SerializeReference]
	private RuntimeNode[] <Inputs>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeReference]
	private RuntimeNode[] <Outputs>k__BackingField; //Field offset: 0x18

	public internal RuntimeNode[] Inputs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public internal RuntimeNode[] Outputs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	protected RuntimeNode() { }

	[CompilerGenerated]
	public RuntimeNode[] get_Inputs() { }

	[CompilerGenerated]
	public RuntimeNode[] get_Outputs() { }

	[CompilerGenerated]
	internal void set_Inputs(RuntimeNode[] value) { }

	[CompilerGenerated]
	internal void set_Outputs(RuntimeNode[] value) { }

}

