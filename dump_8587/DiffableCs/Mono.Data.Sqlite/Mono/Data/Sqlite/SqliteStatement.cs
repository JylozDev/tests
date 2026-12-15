namespace Mono.Data.Sqlite;

internal sealed class SqliteStatement : IDisposable
{
	internal SQLiteBase _sql; //Field offset: 0x10
	internal string _sqlStatement; //Field offset: 0x18
	internal SqliteStatementHandle _sqlite_stmt; //Field offset: 0x20
	internal int _unnamedParameters; //Field offset: 0x28
	internal String[] _paramNames; //Field offset: 0x30
	internal SqliteParameter[] _paramValues; //Field offset: 0x38
	internal SqliteCommand _command; //Field offset: 0x40
	private String[] _types; //Field offset: 0x48

	internal String[] TypeDefinitions
	{
		internal get { } //Length: 5
	}

	internal SqliteStatement(SQLiteBase sqlbase, SqliteStatementHandle stmt, string strCommand, SqliteStatement previous) { }

	private void BindParameter(int index, SqliteParameter param) { }

	internal void BindParameters() { }

	public override void Dispose() { }

	internal String[] get_TypeDefinitions() { }

	internal bool MapParameter(string s, SqliteParameter p) { }

	internal void SetTypes(string typedefs) { }

}

