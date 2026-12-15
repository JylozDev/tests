namespace Tripolygon.UModelerX.Runtime;

public class HotspotLayoutTranslateCommand : HotspotCommand
{
	[SerializeField]
	private int selectedHotspotIndexing; //Field offset: 0x40
	[SerializeField]
	private HotspotLayout translateHotspotLayout; //Field offset: 0x48

	public int SelectedHotspotIndexing
	{
		 get { } //Length: 4
	}

	public HotspotLayoutTranslateCommand() { }

	public virtual void BackupData() { }

	public int get_SelectedHotspotIndexing() { }

	public HotspotLayout GetModifyHotspotLayout() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	public void UpdateHotspotData() { }

}

