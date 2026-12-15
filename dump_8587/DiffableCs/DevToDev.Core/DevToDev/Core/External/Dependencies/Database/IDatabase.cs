namespace DevToDev.Core.External.Dependencies.Database;

internal interface IDatabase : IReleasable
{

	public bool IsInitialized
	{
		 get { } //Length: 0
	}

	public bool DeleteRecord(string tableName, long identifier) { }

	public void ExecuteNonQueryCommand(string commandText) { }

	public bool get_IsInitialized() { }

	public long GetSchemaVersion() { }

	public Task Initialize(string appKey) { }

	public long InsertRecord(string tableName, IReadOnlyDictionary<String, Object> parameters) { }

	public IRecordsReader SelectAllRecords(string tableName) { }

	public IRecordsReader SelectRecordsByColumnsEquality(string tableName, Dictionary<String, Object> parameters) { }

	public IRecordsReader SelectRecordsByIdentifiers(string tableName, Int64[] identifiers) { }

	public void SetSchemaVersion(long version) { }

	public bool UpdateRecord(string tableName, long identifier, IReadOnlyDictionary<String, Object> parameters) { }

}

