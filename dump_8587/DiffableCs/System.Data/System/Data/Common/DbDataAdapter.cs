namespace System.Data.Common;

public abstract class DbDataAdapter : DataAdapter
{
	internal static readonly object s_parameterValueNonNullValue; //Field offset: 0x0
	internal static readonly object s_parameterValueNullValue; //Field offset: 0x8

	private IDbDataAdapter _IDbDataAdapter
	{
		private get { } //Length: 4
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public DbCommand DeleteCommand
	{
		 get { } //Length: 148
		 set { } //Length: 87
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public DbCommand InsertCommand
	{
		 get { } //Length: 148
		 set { } //Length: 87
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public DbCommand SelectCommand
	{
		 get { } //Length: 145
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public DbCommand UpdateCommand
	{
		 get { } //Length: 148
		 set { } //Length: 87
	}

	private static DbDataAdapter() { }

	private IDbDataAdapter get__IDbDataAdapter() { }

	public DbCommand get_DeleteCommand() { }

	public DbCommand get_InsertCommand() { }

	public DbCommand get_SelectCommand() { }

	public DbCommand get_UpdateCommand() { }

	public void set_DeleteCommand(DbCommand value) { }

	public void set_InsertCommand(DbCommand value) { }

	public void set_UpdateCommand(DbCommand value) { }

}

