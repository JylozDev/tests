namespace DevToDev.Core.MicrosoftDataSQLite;

internal class RecordsReader : IRecordsReader, IDisposable
{
	private readonly SqliteCommand command; //Field offset: 0x10
	private readonly SqliteDataReader reader; //Field offset: 0x18

	public RecordsReader(SqliteCommand command, SqliteDataReader reader) { }

	public override void Dispose() { }

	public override Dictionary<String, Object> GetData() { }

	public override bool ReadNext() { }

}

