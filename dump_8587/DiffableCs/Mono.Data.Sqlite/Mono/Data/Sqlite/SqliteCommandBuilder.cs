namespace Mono.Data.Sqlite;

public sealed class SqliteCommandBuilder : DbCommandBuilder
{

	[Browsable(False)]
	public virtual CatalogLocation CatalogLocation
	{
		 get { } //Length: 7
	}

	[Browsable(False)]
	public virtual string CatalogSeparator
	{
		 get { } //Length: 7
	}

	public SqliteDataAdapter DataAdapter
	{
		 set { } //Length: 8
	}

	[Browsable(False)]
	[DefaultValue("[")]
	public virtual string QuotePrefix
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	[Browsable(False)]
	public virtual string QuoteSuffix
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	[Browsable(False)]
	public virtual string SchemaSeparator
	{
		 get { } //Length: 7
	}

	public SqliteCommandBuilder() { }

	public SqliteCommandBuilder(SqliteDataAdapter adp) { }

	protected virtual void ApplyParameterInfo(DbParameter parameter, DataRow row, StatementType statementType, bool whereClause) { }

	public virtual CatalogLocation get_CatalogLocation() { }

	public virtual string get_CatalogSeparator() { }

	public virtual string get_QuotePrefix() { }

	public virtual string get_QuoteSuffix() { }

	public virtual string get_SchemaSeparator() { }

	protected virtual string GetParameterName(string parameterName) { }

	protected virtual string GetParameterName(int parameterOrdinal) { }

	protected virtual string GetParameterPlaceholder(int parameterOrdinal) { }

	protected virtual DataTable GetSchemaTable(DbCommand sourceCommand) { }

	private bool HasSchemaPrimaryKey(DataTable schema) { }

	public virtual string QuoteIdentifier(string unquotedIdentifier) { }

	private void ResetIsUniqueSchemaColumn(DataTable schema) { }

	private void RowUpdatingEventHandler(object sender, RowUpdatingEventArgs e) { }

	public void set_DataAdapter(SqliteDataAdapter value) { }

	public virtual void set_QuotePrefix(string value) { }

	public virtual void set_QuoteSuffix(string value) { }

	protected virtual void SetRowUpdatingHandler(DbDataAdapter adapter) { }

	public virtual string UnquoteIdentifier(string quotedIdentifier) { }

}

