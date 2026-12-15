namespace System.Data;

public interface IDbDataAdapter
{

	public IDbCommand DeleteCommand
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDbCommand InsertCommand
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDbCommand SelectCommand
	{
		 get { } //Length: 0
	}

	public IDbCommand UpdateCommand
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDbCommand get_DeleteCommand() { }

	public IDbCommand get_InsertCommand() { }

	public IDbCommand get_SelectCommand() { }

	public IDbCommand get_UpdateCommand() { }

	public void set_DeleteCommand(IDbCommand value) { }

	public void set_InsertCommand(IDbCommand value) { }

	public void set_UpdateCommand(IDbCommand value) { }

}

