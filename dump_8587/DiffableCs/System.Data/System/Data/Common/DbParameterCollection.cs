namespace System.Data.Common;

[DefaultMember("Item")]
public abstract class DbParameterCollection : MarshalByRefObject, IList, ICollection, IEnumerable
{

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public abstract int Count
	{
		 get { } //Length: 0
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override bool IsFixedSize
	{
		 get { } //Length: 3
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override bool IsReadOnly
	{
		 get { } //Length: 3
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override bool IsSynchronized
	{
		 get { } //Length: 3
	}

	public DbParameter Item
	{
		 get { } //Length: 20
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract object SyncRoot
	{
		 get { } //Length: 0
	}

	private override object System.Collections.IList.Item
	{
		private get { } //Length: 20
		private set { } //Length: 150
	}

	protected DbParameterCollection() { }

	public abstract int Add(object value) { }

	public abstract void Clear() { }

	public abstract bool Contains(string value) { }

	public abstract bool Contains(object value) { }

	public abstract void CopyTo(Array array, int index) { }

	public abstract int get_Count() { }

	public override bool get_IsFixedSize() { }

	public override bool get_IsReadOnly() { }

	public override bool get_IsSynchronized() { }

	public DbParameter get_Item(int index) { }

	public abstract object get_SyncRoot() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract IEnumerator GetEnumerator() { }

	protected abstract DbParameter GetParameter(int index) { }

	public abstract int IndexOf(object value) { }

	public abstract int IndexOf(string parameterName) { }

	public abstract void Insert(int index, object value) { }

	public abstract void Remove(object value) { }

	public abstract void RemoveAt(int index) { }

	protected abstract void SetParameter(int index, DbParameter value) { }

	private override object System.Collections.IList.get_Item(int index) { }

	private override void System.Collections.IList.set_Item(int index, object value) { }

}

