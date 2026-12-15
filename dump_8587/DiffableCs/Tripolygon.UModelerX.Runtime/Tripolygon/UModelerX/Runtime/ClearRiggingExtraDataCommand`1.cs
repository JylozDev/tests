namespace Tripolygon.UModelerX.Runtime;

public class ClearRiggingExtraDataCommand : UMXModelerCommandBase
{
	[SerializeField]
	private List<Int32> index; //Field offset: 0x0
	[SerializeField]
	private List<T> backupData; //Field offset: 0x0

	public ClearRiggingExtraDataCommand`1() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

}

