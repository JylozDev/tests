namespace System.Data.Common;

public static class SchemaTableColumn
{
	public static readonly string ColumnName; //Field offset: 0x0
	public static readonly string ColumnOrdinal; //Field offset: 0x8
	public static readonly string ColumnSize; //Field offset: 0x10
	public static readonly string NumericPrecision; //Field offset: 0x18
	public static readonly string NumericScale; //Field offset: 0x20
	public static readonly string DataType; //Field offset: 0x28
	public static readonly string ProviderType; //Field offset: 0x30
	public static readonly string NonVersionedProviderType; //Field offset: 0x38
	public static readonly string IsLong; //Field offset: 0x40
	public static readonly string AllowDBNull; //Field offset: 0x48
	public static readonly string IsAliased; //Field offset: 0x50
	public static readonly string IsExpression; //Field offset: 0x58
	public static readonly string IsKey; //Field offset: 0x60
	public static readonly string IsUnique; //Field offset: 0x68
	public static readonly string BaseSchemaName; //Field offset: 0x70
	public static readonly string BaseTableName; //Field offset: 0x78
	public static readonly string BaseColumnName; //Field offset: 0x80

	private static SchemaTableColumn() { }

}

