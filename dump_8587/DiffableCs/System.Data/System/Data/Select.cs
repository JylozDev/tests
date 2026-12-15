namespace System.Data;

internal sealed class Select
{
	private sealed class ColumnInfo
	{
		public bool flag; //Field offset: 0x10
		public bool equalsOperator; //Field offset: 0x11
		public BinaryNode expr; //Field offset: 0x18

		public ColumnInfo() { }

	}

	private readonly DataTable _table; //Field offset: 0x10
	private readonly IndexField[] _indexFields; //Field offset: 0x18
	private DataViewRowState _recordStates; //Field offset: 0x20
	private DataExpression _rowFilter; //Field offset: 0x28
	private ExpressionNode _expression; //Field offset: 0x30
	private Index _index; //Field offset: 0x38
	private Int32[] _records; //Field offset: 0x40
	private int _recordCount; //Field offset: 0x48
	private ExpressionNode _linearExpression; //Field offset: 0x50
	private bool _candidatesForBinarySearch; //Field offset: 0x58
	private ColumnInfo[] _candidateColumns; //Field offset: 0x60
	private int _nCandidates; //Field offset: 0x68
	private int _matchedCandidates; //Field offset: 0x6C

	public Select(DataTable table, string filterExpression, string sort, DataViewRowState recordStates) { }

	private bool AcceptRecord(int record) { }

	private void AnalyzeExpression(BinaryNode expr) { }

	private void BuildLinearExpression() { }

	private int CompareClosestCandidateIndexDesc(IndexField[] fields) { }

	private int CompareRecords(int record1, int record2) { }

	private bool CompareSortIndexDesc(IndexField[] fields) { }

	private void CreateIndex() { }

	private int Eval(BinaryNode expr, DataRow row, DataRowVersion version) { }

	private int Evaluate(int record) { }

	private bool FindClosestCandidateIndex() { }

	private int FindFirstMatchingRecord() { }

	private int FindLastMatchingRecord(int lo) { }

	private bool FindSortIndex() { }

	private Range GetBinaryFilteredRecords() { }

	private Int32[] GetLinearFilteredRecords(Range range) { }

	private DataRow[] GetLinearFilteredRows(Range range) { }

	public DataRow[] GetRows() { }

	private void InitCandidateColumns() { }

	private bool IsOperatorIn(ExpressionNode enode) { }

	private bool IsSupportedOperator(int op) { }

	public DataRow[] SelectRows() { }

	private void Sort(int left, int right) { }

}

