namespace Models.Replication.ClanSummaryDataCollectionSerializer;

public class ClanSummaryDataCollectionSerializer : IClanSummaryDataCollectionSerializer
{
	private readonly int _maxCount; //Field offset: 0x10
	private readonly IClanSummaryDataSerializer _serializer; //Field offset: 0x18

	public ClanSummaryDataCollectionSerializer(int maxCount) { }

	public override void Read(IBinaryReadStream stream, out IReadOnlyList<IClanSummaryData>& items) { }

	public override void Write(IBinaryWriteStream stream, int count, IEnumerable<IClanSummaryData> items) { }

}

