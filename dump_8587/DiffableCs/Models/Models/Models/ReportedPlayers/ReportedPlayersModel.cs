namespace Models.Models.ReportedPlayers;

public class ReportedPlayersModel
{
	private class ReportedPlayer
	{
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private long <ReportCooldownEndTs>k__BackingField; //Field offset: 0x18

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public long ReportCooldownEndTs
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public ReportedPlayer(long publicId, long reportCooldownEndTs) { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public long get_ReportCooldownEndTs() { }

		[CompilerGenerated]
		public void set_ReportCooldownEndTs(long value) { }

	}

	private class ReportedPlayerComparer : Comparer<ReportedPlayer>
	{

		public ReportedPlayerComparer() { }

		public virtual int Compare(ReportedPlayer first, ReportedPlayer second) { }

	}

	private readonly DictionaryData<Int64, IPrimitiveData`1<Int64>> _data; //Field offset: 0x10
	private readonly SortedSet<ReportedPlayer> _reportedPlayers; //Field offset: 0x18
	private readonly Dictionary<Int64, ReportedPlayer> _reportedPlayersByPublicId; //Field offset: 0x20

	public ReportedPlayersModel(DictionaryData<Int64, IPrimitiveData`1<Int64>> data) { }

	public void Add(long publicId, long now) { }

	private void AddReportedPlayer(long publicId, long reportCooldownEndTs) { }

	public bool CheckReport(long publicId, long now) { }

	public void Clear() { }

	private void RemoveOldestReport() { }

	private void UpdateReportedPlayer(ReportedPlayer reportedPlayer, long reportCooldownEndTs) { }

}

