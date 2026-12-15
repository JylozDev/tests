namespace System.Data.Common;

internal sealed class DbSchemaRow
{
	private DbSchemaTable _schemaTable; //Field offset: 0x10
	private DataRow _dataRow; //Field offset: 0x18

	internal bool AllowDBNull
	{
		internal get { } //Length: 286
	}

	internal string BaseCatalogName
	{
		internal get { } //Length: 301
	}

	internal string BaseColumnName
	{
		internal get { } //Length: 301
	}

	internal string BaseSchemaName
	{
		internal get { } //Length: 301
	}

	internal string BaseServerName
	{
		internal get { } //Length: 301
	}

	internal string BaseTableName
	{
		internal get { } //Length: 301
	}

	internal string ColumnName
	{
		internal get { } //Length: 259
	}

	internal DataRow DataRow
	{
		internal get { } //Length: 5
	}

	internal bool IsAutoIncrement
	{
		internal get { } //Length: 286
	}

	internal bool IsExpression
	{
		internal get { } //Length: 286
	}

	internal bool IsHidden
	{
		internal get { } //Length: 286
	}

	internal bool IsKey
	{
		internal get { } //Length: 286
	}

	internal bool IsLong
	{
		internal get { } //Length: 286
	}

	internal bool IsReadOnly
	{
		internal get { } //Length: 286
	}

	internal bool IsRowVersion
	{
		internal get { } //Length: 286
	}

	internal bool IsUnique
	{
		internal get { } //Length: 286
	}

	internal DbSchemaRow(DbSchemaTable schemaTable, DataRow dataRow) { }

	internal bool get_AllowDBNull() { }

	internal string get_BaseCatalogName() { }

	internal string get_BaseColumnName() { }

	internal string get_BaseSchemaName() { }

	internal string get_BaseServerName() { }

	internal string get_BaseTableName() { }

	internal string get_ColumnName() { }

	internal DataRow get_DataRow() { }

	internal bool get_IsAutoIncrement() { }

	internal bool get_IsExpression() { }

	internal bool get_IsHidden() { }

	internal bool get_IsKey() { }

	internal bool get_IsLong() { }

	internal bool get_IsReadOnly() { }

	internal bool get_IsRowVersion() { }

	internal bool get_IsUnique() { }

	internal static DbSchemaRow[] GetSortedSchemaRows(DataTable dataTable, bool returnProviderSpecificTypes) { }

}

