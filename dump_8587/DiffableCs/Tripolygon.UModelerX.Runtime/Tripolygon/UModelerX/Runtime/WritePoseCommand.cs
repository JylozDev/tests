namespace Tripolygon.UModelerX.Runtime;

public class WritePoseCommand : UMXModelerCommandBase
{
	[SerializeField]
	private Vector3[] backupTRS; //Field offset: 0x58
	[SerializeField]
	private Vector3[] newTRS; //Field offset: 0x60
	[SerializeField]
	private Int32[] emptySlot; //Field offset: 0x68
	[SerializeField]
	public RiggingData riggingData; //Field offset: 0x70
	[SerializeField]
	public int slot; //Field offset: 0x78

	public virtual UMXCommandModificationType ModificationType
	{
		 get { } //Length: 3
	}

	public WritePoseCommand(RiggingData riggingData, int slot) { }

	public virtual UMXCommandModificationType get_ModificationType() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

}

