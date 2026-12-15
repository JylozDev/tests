namespace System.Data.Common;

public abstract class DbCommandBuilder : Component
{
	private class ParameterNames
	{
		private string _originalPrefix; //Field offset: 0x10
		private string _isNullPrefix; //Field offset: 0x18
		private Regex _parameterNameParser; //Field offset: 0x20
		private DbCommandBuilder _dbCommandBuilder; //Field offset: 0x28
		private String[] _baseParameterNames; //Field offset: 0x30
		private String[] _originalParameterNames; //Field offset: 0x38
		private String[] _nullParameterNames; //Field offset: 0x40
		private Boolean[] _isMutatedName; //Field offset: 0x48
		private int _count; //Field offset: 0x50
		private int _genericParameterCount; //Field offset: 0x54
		private int _adjustedParameterNameMaxLength; //Field offset: 0x58

		internal ParameterNames(DbCommandBuilder dbCommandBuilder, DbSchemaRow[] schemaRows) { }

		private void ApplyProviderSpecificFormat() { }

		private void EliminateConflictingNames() { }

		internal void GenerateMissingNames(DbSchemaRow[] schemaRows) { }

		private int GetAdjustedParameterNameMaxLength() { }

		internal string GetBaseParameterName(int index) { }

		private string GetNextGenericParameterName() { }

		internal string GetNullParameterName(int index) { }

		internal string GetOriginalParameterName(int index) { }

		private void SetAndValidateNamePrefixes() { }

	}

	private DbDataAdapter _dataAdapter; //Field offset: 0x28
	private DbCommand _insertCommand; //Field offset: 0x30
	private DbCommand _updateCommand; //Field offset: 0x38
	private DbCommand _deleteCommand; //Field offset: 0x40
	private MissingMappingAction _missingMappingAction; //Field offset: 0x48
	private ConflictOption _conflictDetection; //Field offset: 0x4C
	private bool _setAllValues; //Field offset: 0x50
	private bool _hasPartialPrimaryKey; //Field offset: 0x51
	private DataTable _dbSchemaTable; //Field offset: 0x58
	private DbSchemaRow[] _dbSchemaRows; //Field offset: 0x60
	private String[] _sourceColumnNames; //Field offset: 0x68
	private ParameterNames _parameterNames; //Field offset: 0x70
	private string _quotedBaseTableName; //Field offset: 0x78
	private CatalogLocation _catalogLocation; //Field offset: 0x80
	private string _catalogSeparator; //Field offset: 0x88
	private string _schemaSeparator; //Field offset: 0x90
	private string _quotePrefix; //Field offset: 0x98
	private string _quoteSuffix; //Field offset: 0xA0
	private string _parameterNamePattern; //Field offset: 0xA8
	private string _parameterMarkerFormat; //Field offset: 0xB0
	private int _parameterNameMaxLength; //Field offset: 0xB8

	[DefaultValue(CatalogLocation::Start (1))]
	public override CatalogLocation CatalogLocation
	{
		 get { } //Length: 7
	}

	[DefaultValue(".")]
	public override string CatalogSeparator
	{
		 get { } //Length: 68
	}

	[DefaultValue(ConflictOption::CompareAllSearchableValues (1))]
	public override ConflictOption ConflictOption
	{
		 get { } //Length: 4
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public DbDataAdapter DataAdapter
	{
		 get { } //Length: 5
		 set { } //Length: 150
	}

	private DbCommand DeleteCommand
	{
		private get { } //Length: 5
		private set { } //Length: 13
	}

	private DbCommand InsertCommand
	{
		private get { } //Length: 5
		private set { } //Length: 13
	}

	internal int ParameterNameMaxLength
	{
		internal get { } //Length: 7
	}

	internal string ParameterNamePattern
	{
		internal get { } //Length: 8
	}

	private string QuotedBaseTableName
	{
		private get { } //Length: 5
	}

	[DefaultValue(null)]
	public override string QuotePrefix
	{
		 get { } //Length: 30
		 set { } //Length: 97
	}

	[DefaultValue(null)]
	public override string QuoteSuffix
	{
		 get { } //Length: 30
		 set { } //Length: 97
	}

	[DefaultValue(".")]
	public override string SchemaSeparator
	{
		 get { } //Length: 68
	}

	[DefaultValue(False)]
	public bool SetAllValues
	{
		 get { } //Length: 5
	}

	private DbCommand UpdateCommand
	{
		private get { } //Length: 5
		private set { } //Length: 13
	}

	protected DbCommandBuilder() { }

	protected abstract void ApplyParameterInfo(DbParameter parameter, DataRow row, StatementType statementType, bool whereClause) { }

	private void BuildCache(bool closeConnection, DataRow dataRow, bool useColumnsForParameterNames) { }

	private DbCommand BuildDeleteCommand(DataTableMapping mappings, DataRow dataRow) { }

	private void BuildInformation(DataTable schemaTable) { }

	private DbCommand BuildInsertCommand(DataTableMapping mappings, DataRow dataRow) { }

	private DbCommand BuildUpdateCommand(DataTableMapping mappings, DataRow dataRow) { }

	private int BuildWhereClause(DataTableMapping mappings, DataRow dataRow, StringBuilder builder, DbCommand command, int parameterCount, bool isUpdate) { }

	private string CreateParameterForNullTest(DbCommand command, string parameterName, string sourceColumn, DataRowVersion version, int parameterCount, object value, DbSchemaRow row, StatementType statementType, bool whereClause) { }

	private string CreateParameterForValue(DbCommand command, string parameterName, string sourceColumn, DataRowVersion version, int parameterCount, object value, DbSchemaRow row, StatementType statementType, bool whereClause) { }

	protected virtual void Dispose(bool disposing) { }

	public override CatalogLocation get_CatalogLocation() { }

	public override string get_CatalogSeparator() { }

	public override ConflictOption get_ConflictOption() { }

	public DbDataAdapter get_DataAdapter() { }

	private DbCommand get_DeleteCommand() { }

	private DbCommand get_InsertCommand() { }

	internal int get_ParameterNameMaxLength() { }

	internal string get_ParameterNamePattern() { }

	private string get_QuotedBaseTableName() { }

	public override string get_QuotePrefix() { }

	public override string get_QuoteSuffix() { }

	public override string get_SchemaSeparator() { }

	public bool get_SetAllValues() { }

	private DbCommand get_UpdateCommand() { }

	private string GetBaseParameterName(int index) { }

	private object GetColumnValue(DataRow row, string columnName, DataTableMapping mappings, DataRowVersion version) { }

	private object GetColumnValue(DataRow row, DataColumn column, DataRowVersion version) { }

	private DataColumn GetDataColumn(string columnName, DataTableMapping tablemapping, DataRow row) { }

	private static DbParameter GetNextParameter(DbCommand command, int pcount) { }

	private string GetNullParameterName(int index) { }

	private string GetOriginalParameterName(int index) { }

	protected abstract string GetParameterName(string parameterName) { }

	protected abstract string GetParameterName(int parameterOrdinal) { }

	protected abstract string GetParameterPlaceholder(int parameterOrdinal) { }

	protected override DataTable GetSchemaTable(DbCommand sourceCommand) { }

	private DbCommand GetSelectCommand() { }

	private bool IncludeInInsertValues(DbSchemaRow row) { }

	private bool IncludeInUpdateSet(DbSchemaRow row) { }

	private bool IncludeInWhereClause(DbSchemaRow row, bool isUpdate) { }

	private bool IncrementWhereCount(DbSchemaRow row) { }

	protected override DbCommand InitializeCommand(DbCommand command) { }

	private string QuotedColumn(string column) { }

	public override string QuoteIdentifier(string unquotedIdentifier) { }

	public override void RefreshSchema() { }

	private static void RemoveExtraParameters(DbCommand command, int usedParameterCount) { }

	protected void RowUpdatingHandler(RowUpdatingEventArgs rowUpdatingEvent) { }

	private void RowUpdatingHandlerBuilder(RowUpdatingEventArgs rowUpdatingEvent) { }

	public void set_DataAdapter(DbDataAdapter value) { }

	private void set_DeleteCommand(DbCommand value) { }

	private void set_InsertCommand(DbCommand value) { }

	public override void set_QuotePrefix(string value) { }

	public override void set_QuoteSuffix(string value) { }

	private void set_UpdateCommand(DbCommand value) { }

	protected abstract void SetRowUpdatingHandler(DbDataAdapter adapter) { }

	public override string UnquoteIdentifier(string quotedIdentifier) { }

}

