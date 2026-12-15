namespace System.Data.Common;

public class RowUpdatingEventArgs : EventArgs
{
	private IDbCommand _command; //Field offset: 0x10
	private StatementType _statementType; //Field offset: 0x18
	private DataTableMapping _tableMapping; //Field offset: 0x20
	private Exception _errors; //Field offset: 0x28
	private DataRow _dataRow; //Field offset: 0x30
	private UpdateStatus _status; //Field offset: 0x38

	protected override IDbCommand BaseCommand
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public IDbCommand Command
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	public Exception Errors
	{
		 set { } //Length: 13
	}

	public DataRow Row
	{
		 get { } //Length: 5
	}

	public StatementType StatementType
	{
		 get { } //Length: 4
	}

	public UpdateStatus Status
	{
		 get { } //Length: 4
		 set { } //Length: 77
	}

	public DataTableMapping TableMapping
	{
		 get { } //Length: 5
	}

	protected override IDbCommand get_BaseCommand() { }

	public IDbCommand get_Command() { }

	public DataRow get_Row() { }

	public StatementType get_StatementType() { }

	public UpdateStatus get_Status() { }

	public DataTableMapping get_TableMapping() { }

	protected override void set_BaseCommand(IDbCommand value) { }

	public void set_Command(IDbCommand value) { }

	public void set_Errors(Exception value) { }

	public void set_Status(UpdateStatus value) { }

}

