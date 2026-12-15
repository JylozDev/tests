namespace Tripolygon.UModelerX.Runtime;

public class UMXCommandInitializedEventArgs : EventArgs
{
	[CompilerGenerated]
	private readonly String[] <UndoItems>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly String[] <RedoItems>k__BackingField; //Field offset: 0x18

	public String[] RedoItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public String[] UndoItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UMXCommandInitializedEventArgs(String[] undoItems, String[] redoItems) { }

	[CompilerGenerated]
	public String[] get_RedoItems() { }

	[CompilerGenerated]
	public String[] get_UndoItems() { }

}

