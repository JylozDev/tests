namespace Epic.OnlineServices.ProgressionSnapshot;

public sealed class ProgressionSnapshotInterface : Handle
{
	public const int ADDPROGRESSION_API_LATEST = 1; //Field offset: 0x0
	public const int BEGINSNAPSHOT_API_LATEST = 1; //Field offset: 0x0
	public const int DELETESNAPSHOT_API_LATEST = 1; //Field offset: 0x0
	public const int ENDSNAPSHOT_API_LATEST = 1; //Field offset: 0x0
	public const int INVALID_PROGRESSIONSNAPSHOTID = 0; //Field offset: 0x0
	public const int SUBMITSNAPSHOT_API_LATEST = 1; //Field offset: 0x0

	public ProgressionSnapshotInterface() { }

	public ProgressionSnapshotInterface(IntPtr innerHandle) { }

	public Result AddProgression(ref AddProgressionOptions options) { }

	public Result BeginSnapshot(ref BeginSnapshotOptions options, out uint outSnapshotId) { }

	public void DeleteSnapshot(ref DeleteSnapshotOptions options, object clientData, OnDeleteSnapshotCallback completionDelegate) { }

	public Result EndSnapshot(ref EndSnapshotOptions options) { }

	public void SubmitSnapshot(ref SubmitSnapshotOptions options, object clientData, OnSubmitSnapshotCallback completionDelegate) { }

}

