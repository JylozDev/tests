namespace System.Data.Common;

internal sealed class DbSchemaTable
{
	private enum ColumnEnum : int
	{
		ColumnName = 0,
		ColumnOrdinal = 1,
		ColumnSize = 2,
		BaseServerName = 3,
		BaseCatalogName = 4,
		BaseColumnName = 5,
		BaseSchemaName = 6,
		BaseTableName = 7,
		IsAutoIncrement = 8,
		IsUnique = 9,
		IsKey = 10,
		IsRowVersion = 11,
		DataType = 12,
		ProviderSpecificDataType = 13,
		AllowDBNull = 14,
		ProviderType = 15,
		IsExpression = 16,
		IsHidden = 17,
		IsLong = 18,
		IsReadOnly = 19,
		SchemaMappingUnsortedIndex = 20,
	}

	private static readonly String[] s_DBCOLUMN_NAME; //Field offset: 0x0
	internal DataTable _dataTable; //Field offset: 0x10
	private DataColumnCollection _columns; //Field offset: 0x18
	private DataColumn[] _columnCache; //Field offset: 0x20
	private bool _returnProviderSpecificTypes; //Field offset: 0x28

	internal DataColumn AllowDBNull
	{
		internal get { } //Length: 16
	}

	internal DataColumn BaseCatalogName
	{
		internal get { } //Length: 16
	}

	internal DataColumn BaseColumnName
	{
		internal get { } //Length: 16
	}

	internal DataColumn BaseSchemaName
	{
		internal get { } //Length: 16
	}

	internal DataColumn BaseServerName
	{
		internal get { } //Length: 16
	}

	internal DataColumn BaseTableName
	{
		internal get { } //Length: 16
	}

	internal DataColumn ColumnName
	{
		internal get { } //Length: 13
	}

	internal DataColumn IsAutoIncrement
	{
		internal get { } //Length: 16
	}

	internal DataColumn IsExpression
	{
		internal get { } //Length: 16
	}

	internal DataColumn IsHidden
	{
		internal get { } //Length: 16
	}

	internal DataColumn IsKey
	{
		internal get { } //Length: 16
	}

	internal DataColumn IsLong
	{
		internal get { } //Length: 16
	}

	internal DataColumn IsReadOnly
	{
		internal get { } //Length: 16
	}

	internal DataColumn IsRowVersion
	{
		internal get { } //Length: 16
	}

	internal DataColumn IsUnique
	{
		internal get { } //Length: 16
	}

	private static DbSchemaTable() { }

	internal DbSchemaTable(DataTable dataTable, bool returnProviderSpecificTypes) { }

	private DataColumn CachedDataColumn(ColumnEnum column) { }

	private DataColumn CachedDataColumn(ColumnEnum column, ColumnEnum column2) { }

	internal DataColumn get_AllowDBNull() { }

	internal DataColumn get_BaseCatalogName() { }

	internal DataColumn get_BaseColumnName() { }

	internal DataColumn get_BaseSchemaName() { }

	internal DataColumn get_BaseServerName() { }

	internal DataColumn get_BaseTableName() { }

	internal DataColumn get_ColumnName() { }

	internal DataColumn get_IsAutoIncrement() { }

	internal DataColumn get_IsExpression() { }

	internal DataColumn get_IsHidden() { }

	internal DataColumn get_IsKey() { }

	internal DataColumn get_IsLong() { }

	internal DataColumn get_IsReadOnly() { }

	internal DataColumn get_IsRowVersion() { }

	internal DataColumn get_IsUnique() { }

}

