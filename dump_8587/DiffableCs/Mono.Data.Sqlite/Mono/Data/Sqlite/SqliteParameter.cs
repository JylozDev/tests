namespace Mono.Data.Sqlite;

public sealed class SqliteParameter : DbParameter, ICloneable
{
	internal int _dbType; //Field offset: 0x18
	private DataRowVersion _rowVersion; //Field offset: 0x1C
	private object _objValue; //Field offset: 0x20
	private string _sourceColumn; //Field offset: 0x28
	private string _parameterName; //Field offset: 0x30
	private int _dataSize; //Field offset: 0x38
	private bool _nullable; //Field offset: 0x3C
	private bool _nullMapping; //Field offset: 0x3D

	[DbProviderSpecificTypeProperty(True)]
	[RefreshProperties(RefreshProperties::All (1))]
	public virtual DbType DbType
	{
		 get { } //Length: 199
		 set { } //Length: 4
	}

	public virtual ParameterDirection Direction
	{
		 get { } //Length: 6
		 set { } //Length: 80
	}

	public virtual bool IsNullable
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public virtual string ParameterName
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	[DefaultValue(0)]
	public virtual int Size
	{
		 set { } //Length: 4
	}

	public virtual string SourceColumn
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public virtual bool SourceColumnNullMapping
	{
		 set { } //Length: 4
	}

	public virtual DataRowVersion SourceVersion
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[RefreshProperties(RefreshProperties::All (1))]
	[TypeConverter(typeof(StringConverter))]
	public virtual object Value
	{
		 get { } //Length: 5
		 set { } //Length: 201
	}

	public SqliteParameter() { }

	public SqliteParameter(string parameterName, object value) { }

	public SqliteParameter(string parameterName, DbType parameterType, int parameterSize, string sourceColumn, DataRowVersion rowVersion) { }

	private SqliteParameter(SqliteParameter source) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public SqliteParameter(string parameterName, DbType parameterType, int parameterSize, ParameterDirection direction, bool isNullable, byte precision, byte scale, string sourceColumn, DataRowVersion rowVersion, object value) { }

	public override object Clone() { }

	public virtual DbType get_DbType() { }

	public virtual ParameterDirection get_Direction() { }

	public virtual bool get_IsNullable() { }

	public virtual string get_ParameterName() { }

	public virtual string get_SourceColumn() { }

	public virtual DataRowVersion get_SourceVersion() { }

	public virtual object get_Value() { }

	public virtual void set_DbType(DbType value) { }

	public virtual void set_Direction(ParameterDirection value) { }

	public virtual void set_IsNullable(bool value) { }

	public virtual void set_ParameterName(string value) { }

	public virtual void set_Size(int value) { }

	public virtual void set_SourceColumn(string value) { }

	public virtual void set_SourceColumnNullMapping(bool value) { }

	public virtual void set_SourceVersion(DataRowVersion value) { }

	public virtual void set_Value(object value) { }

}

