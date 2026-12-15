namespace Tripolygon.UModelerX.Runtime;

public class UMXCommentaryCommand : UMXModelerCommandBase, IUMXCommandUndoLabel
{
	[SerializeField]
	private string label; //Field offset: 0x58

	protected virtual bool ModelerRequired
	{
		 get { } //Length: 3
	}

	public override string UndoRedoLabel
	{
		 get { } //Length: 5
	}

	public UMXCommentaryCommand() { }

	public UMXCommentaryCommand(string label) { }

	protected virtual bool get_ModelerRequired() { }

	public override string get_UndoRedoLabel() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

}

