namespace Tripolygon.UModelerX.Runtime;

public interface ICommand
{

	public bool IsUndo
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void Execute(UMXCommandContext commandContext) { }

	public bool get_IsUndo() { }

	public void set_IsUndo(bool value) { }

	public void Undo(UMXCommandContext commandContext) { }

}

