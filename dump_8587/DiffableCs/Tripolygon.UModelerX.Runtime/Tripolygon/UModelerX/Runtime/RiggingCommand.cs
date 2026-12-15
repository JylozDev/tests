namespace Tripolygon.UModelerX.Runtime;

public class RiggingCommand : UMXModelerCommandBase
{
	[SerializeField]
	private RiggingDataBackup prevRiggingData; //Field offset: 0x58

	public RiggingCommand() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	internal virtual void OnPostUndo() { }

	protected virtual void OnPreExecute() { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

}

