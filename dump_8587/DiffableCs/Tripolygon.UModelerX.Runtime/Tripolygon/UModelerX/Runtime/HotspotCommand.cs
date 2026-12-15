namespace Tripolygon.UModelerX.Runtime;

public abstract class HotspotCommand : UMXCommand
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public int hotspotIndex; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal bool <BackupHotspot>b__0(HotspotLayout a) { }

	}

	[SerializeField]
	private UModelerXHotspot hotspot; //Field offset: 0x30
	[SerializeField]
	private List<HotspotLayout> hotspotBackupData; //Field offset: 0x38

	public override EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	[ValidationNotNull]
	public UModelerXHotspot Hotspot
	{
		 get { } //Length: 140
		 set { } //Length: 13
	}

	public override UMXCommandModificationType ModificationType
	{
		 get { } //Length: 6
	}

	protected HotspotCommand() { }

	public override void BackupData() { }

	protected void BackupHotspot(int hotspotIndex) { }

	public override EdBuildHint get_BuildHint() { }

	public UModelerXHotspot get_Hotspot() { }

	public override UMXCommandModificationType get_ModificationType() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	internal virtual void OnPostUndo() { }

	protected virtual void OnPreExecute() { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	public override void RestoreData() { }

	public void set_Hotspot(UModelerXHotspot value) { }

	protected void SetDirty() { }

}

