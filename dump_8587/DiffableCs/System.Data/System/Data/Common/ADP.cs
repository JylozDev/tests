namespace System.Data.Common;

internal static class ADP
{
	private static readonly Type s_stackOverflowType; //Field offset: 0x0
	private static readonly Type s_outOfMemoryType; //Field offset: 0x8
	private static readonly Type s_threadAbortType; //Field offset: 0x10
	private static readonly Type s_nullReferenceType; //Field offset: 0x18
	private static readonly Type s_accessViolationType; //Field offset: 0x20
	private static readonly Type s_securityType; //Field offset: 0x28
	internal static readonly string StrEmpty; //Field offset: 0x30
	internal static readonly String[] AzureSqlServerEndpoints; //Field offset: 0x38
	internal static readonly IntPtr PtrZero; //Field offset: 0x40
	internal static readonly int PtrSize; //Field offset: 0x48

	private static ADP() { }

	internal static ArgumentException Argument(string error) { }

	internal static ArgumentException Argument(string error, string parameter) { }

	internal static ArgumentNullException ArgumentNull(string parameter) { }

	internal static ArgumentNullException ArgumentNull(string parameter, string error) { }

	internal static ArgumentOutOfRangeException ArgumentOutOfRange(string parameterName) { }

	internal static ArgumentOutOfRangeException ArgumentOutOfRange(string message, string parameterName) { }

	internal static string BuildQuotedString(string quotePrefix, string quoteSuffix, string unQuotedString) { }

	internal static void BuildSchemaTableInfoTableNames(String[] columnNameArray) { }

	internal static IndexOutOfRangeException CollectionIndexInt32(int index, Type collection, int count) { }

	internal static InvalidCastException CollectionInvalidType(Type collection, Type itemType, object invalidValue) { }

	internal static ArgumentNullException CollectionNullValue(string parameter, Type collection, Type itemType) { }

	internal static ArgumentException CollectionRemoveInvalidObject(Type itemType, ICollection collection) { }

	internal static Exception CollectionUniqueValue(Type itemType, string propertyName, string propertyValue) { }

	internal static Exception ColumnsAddNullAttempt(string parameter) { }

	internal static InvalidOperationException ColumnSchemaExpression(string srcColumn, string cacheColumn) { }

	internal static InvalidOperationException ColumnSchemaMismatch(string srcColumn, Type srcType, DataColumn column) { }

	internal static InvalidOperationException ColumnSchemaMissing(string cacheColumn, string tableName, string srcColumn) { }

	internal static Exception ColumnsIndexInt32(int index, IColumnMappingCollection collection) { }

	internal static Exception ColumnsIsNotParent(ICollection collection) { }

	internal static Exception ColumnsIsParent(ICollection collection) { }

	internal static Exception ColumnsUniqueSourceColumn(string srcColumn) { }

	internal static bool CompareInsensitiveInvariant(string strvalue, string strconst) { }

	private static InvalidOperationException DataMapping(string error) { }

	internal static InvalidOperationException DynamicSQLJoinUnsupported() { }

	internal static InvalidOperationException DynamicSQLNestedQuote(string name, string quote) { }

	internal static InvalidOperationException DynamicSQLNoKeyInfoDelete() { }

	internal static InvalidOperationException DynamicSQLNoKeyInfoRowVersionDelete() { }

	internal static InvalidOperationException DynamicSQLNoKeyInfoRowVersionUpdate() { }

	internal static InvalidOperationException DynamicSQLNoKeyInfoUpdate() { }

	internal static InvalidOperationException DynamicSQLNoTableInfo() { }

	private static int GenerateUniqueName(Dictionary<String, Int32> hash, ref string columnName, int index, int uniqueIndex) { }

	internal static IndexOutOfRangeException IndexOutOfRange(string error) { }

	internal static ArgumentOutOfRangeException InvalidAcceptRejectRule(AcceptRejectRule value) { }

	internal static InvalidCastException InvalidCast(string error, Exception inner) { }

	internal static InvalidCastException InvalidCast(string error) { }

	internal static ArgumentOutOfRangeException InvalidConflictOptions(ConflictOption value) { }

	internal static ArgumentOutOfRangeException InvalidEnumerationValue(Type type, int value) { }

	internal static ArgumentOutOfRangeException InvalidMissingMappingAction(MissingMappingAction value) { }

	internal static ArgumentOutOfRangeException InvalidMissingSchemaAction(MissingSchemaAction value) { }

	internal static InvalidOperationException InvalidOperation(string error) { }

	internal static ArgumentOutOfRangeException InvalidRule(Rule value) { }

	internal static Exception InvalidSeekOrigin(string parameterName) { }

	internal static Exception InvalidSourceColumn(string parameter) { }

	internal static ArgumentOutOfRangeException InvalidStatementType(StatementType value) { }

	internal static ArgumentOutOfRangeException InvalidUpdateStatus(UpdateStatus value) { }

	internal static bool IsCatchableExceptionType(Exception e) { }

	internal static bool IsCatchableOrSecurityExceptionType(Exception e) { }

	internal static bool IsNull(object value) { }

	internal static InvalidOperationException MissingColumnMapping(string srcColumn) { }

	internal static InvalidOperationException MissingSourceCommand() { }

	internal static InvalidOperationException MissingSourceCommandConnection() { }

	internal static InvalidOperationException NoQuoteChange() { }

	internal static Exception NotADataColumnMapping(object value) { }

	internal static NotSupportedException NotSupported() { }

	internal static NotSupportedException NotSupported(string error) { }

	internal static ArgumentException ParametersIsNotParent(Type parameterType, ICollection collection) { }

	internal static ArgumentException ParametersIsParent(Type parameterType, ICollection collection) { }

	internal static int SrcCompare(string strA, string strB) { }

	internal static Exception TablesUniqueSourceTable(string srcTable) { }

	private static void TraceException(string trace, Exception e) { }

	internal static void TraceExceptionAsReturnValue(Exception e) { }

	internal static void TraceExceptionForCapture(Exception e) { }

	internal static void TraceExceptionWithoutRethrow(Exception e) { }

	internal static Exception WrongType(Type got, Type expected) { }

}

