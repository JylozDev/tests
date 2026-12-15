namespace Analytics.Providers;

public class FluentBatchAnalyticsProvider : IFluentAnalyticsBatchProvider, IFluentAnalyticsProvider, IDisposable
{
	[IsReadOnly]
	private struct Record
	{
		[CompilerGenerated]
		private readonly AnalyticsRequest <Request>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly long <Ts>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		private readonly string <Uid>k__BackingField; //Field offset: 0x10

		public AnalyticsRequest Request
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public long Ts
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public string Uid
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public Record(AnalyticsRequest request, long ts, string uid) { }

		[CompilerGenerated]
		public AnalyticsRequest get_Request() { }

		[CompilerGenerated]
		public long get_Ts() { }

		[CompilerGenerated]
		public string get_Uid() { }

	}

	private readonly CircularBuffer<Record> _records; //Field offset: 0x10
	private readonly MemoryStream _batchStream; //Field offset: 0x18
	private readonly MemoryStream _recordStream; //Field offset: 0x20
	private readonly Utf8JsonWriter _batchWriter; //Field offset: 0x28
	private readonly Utf8JsonWriter _recordWriter; //Field offset: 0x30
	private readonly ISink _sink; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	private readonly int _maxRecordsCount; //Field offset: 0x48
	private readonly string _platform; //Field offset: 0x50
	private readonly string _version; //Field offset: 0x58
	private string _uid; //Field offset: 0x60

	public override bool HasFullBatch
	{
		 get { } //Length: 66
	}

	public override bool HasPendingRequests
	{
		 get { } //Length: 64
	}

	public override int PendingRequestsCount
	{
		 get { } //Length: 60
	}

	public FluentBatchAnalyticsProvider(ISink sink, INow now, int maxRecordsCount) { }

	public override void Dispose() { }

	public override bool get_HasFullBatch() { }

	public override bool get_HasPendingRequests() { }

	public override int get_PendingRequestsCount() { }

	public override void Send(AnalyticsRequest request) { }

	public override void SendBatch() { }

	public override void SetUserId(string id) { }

	private bool TryWriteRecord(in Record record) { }

}

