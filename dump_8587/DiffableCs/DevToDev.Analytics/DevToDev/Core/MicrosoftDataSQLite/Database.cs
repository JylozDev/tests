namespace DevToDev.Core.MicrosoftDataSQLite;

internal class Database : IDatabase, IReleasable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, Object>, String> <>9__11_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, Object>, String> <>9__12_0; //Field offset: 0x10
		public static Func<KeyValuePair`2<String, Object>, String> <>9__12_1; //Field offset: 0x18
		public static Func<String, String> <>9__13_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal string <InsertRecord>b__12_0(KeyValuePair<String, Object> x) { }

		internal string <InsertRecord>b__12_1(KeyValuePair<String, Object> x) { }

		internal string <SelectRecordsByColumnsEquality>b__11_0(KeyValuePair<String, Object> x) { }

		internal string <UpdateRecord>b__13_0(string x) { }

	}

	[CompilerGenerated]
	private struct <Initialize>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Database <>4__this; //Field offset: 0x20
		public string appKey; //Field offset: 0x28
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IStorageSettings storageSettings; //Field offset: 0x10
	private SqliteConnection connection; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsInitialized>k__BackingField; //Field offset: 0x20

	public private override bool IsInitialized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public Database(IStorageSettings storageSettings) { }

	public override bool DeleteRecord(string tableName, long identifier) { }

	public override void ExecuteNonQueryCommand(string commandText) { }

	[CompilerGenerated]
	public override bool get_IsInitialized() { }

	public override long GetSchemaVersion() { }

	[AsyncStateMachine(typeof(<Initialize>d__7))]
	public override Task Initialize(string appKey) { }

	public override long InsertRecord(string tableName, IReadOnlyDictionary<String, Object> parameters) { }

	public override void Release() { }

	public override IRecordsReader SelectAllRecords(string tableName) { }

	public override IRecordsReader SelectRecordsByColumnsEquality(string tableName, Dictionary<String, Object> parameters) { }

	public override IRecordsReader SelectRecordsByIdentifiers(string tableName, Int64[] identifiers) { }

	[CompilerGenerated]
	private void set_IsInitialized(bool value) { }

	public override void SetSchemaVersion(long version) { }

	public override bool UpdateRecord(string tableName, long identifier, IReadOnlyDictionary<String, Object> parameters) { }

}

