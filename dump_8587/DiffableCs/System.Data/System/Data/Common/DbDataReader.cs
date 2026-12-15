namespace System.Data.Common;

[DefaultMember("Item")]
public abstract class DbDataReader : MarshalByRefObject, IDataReader, IDisposable, IDataRecord, IEnumerable, IAsyncDisposable
{

	public abstract int FieldCount
	{
		 get { } //Length: 0
	}

	public abstract object Item
	{
		 get { } //Length: 0
	}

	public abstract object Item
	{
		 get { } //Length: 0
	}

	public abstract int RecordsAffected
	{
		 get { } //Length: 0
	}

	public override int VisibleFieldCount
	{
		 get { } //Length: 20
	}

	protected DbDataReader() { }

	public override void Close() { }

	protected override void Dispose(bool disposing) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override void Dispose() { }

	public override ValueTask DisposeAsync() { }

	public abstract int get_FieldCount() { }

	public abstract object get_Item(string name) { }

	public abstract object get_Item(int ordinal) { }

	public abstract int get_RecordsAffected() { }

	public override int get_VisibleFieldCount() { }

	public abstract bool GetBoolean(int ordinal) { }

	public abstract string GetDataTypeName(int ordinal) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract IEnumerator GetEnumerator() { }

	public abstract Type GetFieldType(int ordinal) { }

	public abstract int GetInt32(int ordinal) { }

	public abstract long GetInt64(int ordinal) { }

	public abstract string GetName(int ordinal) { }

	public abstract int GetOrdinal(string name) { }

	public override DataTable GetSchemaTable() { }

	public abstract string GetString(int ordinal) { }

	public abstract object GetValue(int ordinal) { }

	public abstract int GetValues(Object[] values) { }

	public abstract bool IsDBNull(int ordinal) { }

	public abstract bool NextResult() { }

	public abstract bool Read() { }

}

