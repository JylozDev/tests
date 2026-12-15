namespace Mono.Data.Sqlite;

[DefaultMember("Item")]
[Editor("Microsoft.VSDesigner.Data.Design.DBParametersEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[ListBindable(False)]
public sealed class SqliteParameterCollection : DbParameterCollection
{
	private SqliteCommand _command; //Field offset: 0x18
	private List<SqliteParameter> _parameterList; //Field offset: 0x20
	private bool _unboundFlag; //Field offset: 0x28

	public virtual int Count
	{
		 get { } //Length: 60
	}

	public virtual bool IsFixedSize
	{
		 get { } //Length: 3
	}

	public virtual bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public virtual bool IsSynchronized
	{
		 get { } //Length: 3
	}

	public SqliteParameter Item
	{
		 get { } //Length: 147
	}

	public virtual object SyncRoot
	{
		 get { } //Length: 3
	}

	internal SqliteParameterCollection(SqliteCommand cmd) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public virtual int Add(object value) { }

	public int Add(SqliteParameter parameter) { }

	public SqliteParameter AddWithValue(string parameterName, object value) { }

	public virtual void Clear() { }

	public virtual bool Contains(string parameterName) { }

	public virtual bool Contains(object value) { }

	public virtual void CopyTo(Array array, int index) { }

	public virtual int get_Count() { }

	public virtual bool get_IsFixedSize() { }

	public virtual bool get_IsReadOnly() { }

	public virtual bool get_IsSynchronized() { }

	public SqliteParameter get_Item(int index) { }

	public virtual object get_SyncRoot() { }

	public virtual IEnumerator GetEnumerator() { }

	protected virtual DbParameter GetParameter(int index) { }

	public virtual int IndexOf(string parameterName) { }

	public virtual int IndexOf(object value) { }

	public virtual void Insert(int index, object value) { }

	internal void MapParameters(SqliteStatement activeStatement) { }

	public virtual void Remove(object value) { }

	public virtual void RemoveAt(int index) { }

	protected virtual void SetParameter(int index, DbParameter value) { }

	internal void Unbind() { }

}

