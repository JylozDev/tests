namespace Tripolygon.UModelerX.Editor.Modelings;

public abstract class ExtraPoolCommand : UMXModelerCommandBase
{
	[SerializeField]
	public U[] BackupDatas; //Field offset: 0x0
	[SerializeField]
	public EdElemHeader[] BackupHeaders; //Field offset: 0x0
	[SerializeField]
	public Boolean[] BackupEnabled; //Field offset: 0x0
	[SerializeField]
	public U[] RestoreDatas; //Field offset: 0x0
	[SerializeField]
	public EdElemHeader[] RestoreHeaders; //Field offset: 0x0
	[SerializeField]
	public Boolean[] RestoreEnabled; //Field offset: 0x0

	protected abstract Int32[] KeyIDs
	{
		 get { } //Length: 0
	}

	protected ExtraPoolCommand`2() { }

	protected void BackupExtraPoolData() { }

	protected abstract Int32[] get_KeyIDs() { }

	protected T GetPool() { }

	protected virtual bool OnRedo(UMXCommandContext commandContext) { }

	private void RecordData(out U[] restoreDatas, out EdElemHeader[] restoreHeaders, out Boolean[] restoreEnabled) { }

	private void RecordData(U[] restoreDatas, EdElemHeader[] restoreHeaders, Boolean[] restoreEnabled) { }

	protected void RecordRestoreData() { }

	private void RestoreData(U[] restoreDatas, EdElemHeader[] restoreHeaders, Boolean[] restoreEnabled) { }

	protected void UndoExtraPoolData() { }

	protected override void UpdateHint() { }

}

