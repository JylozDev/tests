namespace System.Data;

public interface IDataReader : IDisposable, IDataRecord
{

	public void Close() { }

	public DataTable GetSchemaTable() { }

	public bool Read() { }

}

