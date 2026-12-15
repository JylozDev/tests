namespace Tripolygon.UModelerX.Runtime;

public class HotspotLayoutDeleteCommand : HotspotCommand
{
	[SerializeField]
	private int SelectedHotspotIndexing; //Field offset: 0x40

	public HotspotLayoutDeleteCommand() { }

	public virtual void BackupData() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

}

