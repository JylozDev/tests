namespace System.Data.Common;

public abstract class DbParameter : MarshalByRefObject
{

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[RefreshProperties(RefreshProperties::All (1))]
	public abstract DbType DbType
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[DefaultValue(ParameterDirection::Input (1))]
	[RefreshProperties(RefreshProperties::All (1))]
	public abstract ParameterDirection Direction
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[Browsable(False)]
	[DesignOnly(True)]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract bool IsNullable
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[DefaultValue(null)]
	public abstract string ParameterName
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract int Size
	{
		 set { } //Length: 0
	}

	[DefaultValue(null)]
	public abstract string SourceColumn
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[DefaultValue(False)]
	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[RefreshProperties(RefreshProperties::All (1))]
	public abstract bool SourceColumnNullMapping
	{
		 set { } //Length: 0
	}

	[DefaultValue(DataRowVersion::Current (512))]
	public override DataRowVersion SourceVersion
	{
		 get { } //Length: 6
		 set { } //Length: 3
	}

	[DefaultValue(null)]
	[RefreshProperties(RefreshProperties::All (1))]
	public abstract object Value
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	protected DbParameter() { }

	public abstract DbType get_DbType() { }

	public abstract ParameterDirection get_Direction() { }

	public abstract bool get_IsNullable() { }

	public abstract string get_ParameterName() { }

	public abstract string get_SourceColumn() { }

	public override DataRowVersion get_SourceVersion() { }

	public abstract object get_Value() { }

	public abstract void set_DbType(DbType value) { }

	public abstract void set_Direction(ParameterDirection value) { }

	public abstract void set_IsNullable(bool value) { }

	public abstract void set_ParameterName(string value) { }

	public abstract void set_Size(int value) { }

	public abstract void set_SourceColumn(string value) { }

	public abstract void set_SourceColumnNullMapping(bool value) { }

	public override void set_SourceVersion(DataRowVersion value) { }

	public abstract void set_Value(object value) { }

}

