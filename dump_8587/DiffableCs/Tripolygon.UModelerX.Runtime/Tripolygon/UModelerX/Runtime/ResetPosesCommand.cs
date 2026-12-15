namespace Tripolygon.UModelerX.Runtime;

public class ResetPosesCommand : UMXModelerCommandBase
{
	[SerializeField]
	private bool backup; //Field offset: 0x58
	[SerializeField]
	private UMXTRS[] backupUMXTRS; //Field offset: 0x60

	public ResetPosesCommand() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

}

