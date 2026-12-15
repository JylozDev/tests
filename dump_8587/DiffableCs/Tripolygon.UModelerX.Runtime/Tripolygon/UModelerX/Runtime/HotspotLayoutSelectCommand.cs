namespace Tripolygon.UModelerX.Runtime;

public class HotspotLayoutSelectCommand : HotspotCommand
{
	[SerializeField]
	public int NewSelectedHotspotIndexing; //Field offset: 0x40
	[SerializeField]
	private int OldSelectedHotspotIndexing; //Field offset: 0x44

	public HotspotLayoutSelectCommand() { }

	public virtual void BackupData() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

}

