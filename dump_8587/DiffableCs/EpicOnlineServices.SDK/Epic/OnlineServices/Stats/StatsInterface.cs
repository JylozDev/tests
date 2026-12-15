namespace Epic.OnlineServices.Stats;

public sealed class StatsInterface : Handle
{
	public const int COPYSTATBYINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int COPYSTATBYNAME_API_LATEST = 1; //Field offset: 0x0
	public const int GETSTATCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int GETSTATSCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int INGESTDATA_API_LATEST = 1; //Field offset: 0x0
	public const int INGESTSTAT_API_LATEST = 3; //Field offset: 0x0
	public const int MAX_INGEST_STATS = 3000; //Field offset: 0x0
	public const int MAX_QUERY_STATS = 1000; //Field offset: 0x0
	public const int QUERYSTATS_API_LATEST = 3; //Field offset: 0x0
	public const int STAT_API_LATEST = 1; //Field offset: 0x0
	public const int TIME_UNDEFINED = -1; //Field offset: 0x0

	public StatsInterface() { }

	public StatsInterface(IntPtr innerHandle) { }

	public Result CopyStatByIndex(ref CopyStatByIndexOptions options, out Nullable<Stat>& outStat) { }

	public Result CopyStatByName(ref CopyStatByNameOptions options, out Nullable<Stat>& outStat) { }

	public uint GetStatsCount(ref GetStatCountOptions options) { }

	public void IngestStat(ref IngestStatOptions options, object clientData, OnIngestStatCompleteCallback completionDelegate) { }

	public void QueryStats(ref QueryStatsOptions options, object clientData, OnQueryStatsCompleteCallback completionDelegate) { }

}

