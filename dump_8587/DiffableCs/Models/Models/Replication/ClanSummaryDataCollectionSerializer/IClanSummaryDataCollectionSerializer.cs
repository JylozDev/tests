namespace Models.Replication.ClanSummaryDataCollectionSerializer;

public interface IClanSummaryDataCollectionSerializer
{

	public void Read(IBinaryReadStream stream, out IReadOnlyList<IClanSummaryData>& items) { }

	public void Write(IBinaryWriteStream stream, int count, IEnumerable<IClanSummaryData> items) { }

}

