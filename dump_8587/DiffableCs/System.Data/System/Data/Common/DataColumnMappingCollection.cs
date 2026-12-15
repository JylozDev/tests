namespace System.Data.Common;

[DefaultMember("Item")]
public sealed class DataColumnMappingCollection : MarshalByRefObject, IColumnMappingCollection, IList, ICollection, IEnumerable
{
	private List<DataColumnMapping> _items; //Field offset: 0x18

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public override int Count
	{
		 get { } //Length: 65
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public DataColumnMapping Item
	{
		 get { } //Length: 94
		 set { } //Length: 201
	}

	private Type ItemType
	{
		private get { } //Length: 77
	}

	private override bool System.Collections.ICollection.IsSynchronized
	{
		private get { } //Length: 3
	}

	private override object System.Collections.ICollection.SyncRoot
	{
		private get { } //Length: 4
	}

	private override bool System.Collections.IList.IsFixedSize
	{
		private get { } //Length: 3
	}

	private override bool System.Collections.IList.IsReadOnly
	{
		private get { } //Length: 3
	}

	private override object System.Collections.IList.Item
	{
		private get { } //Length: 94
		private set { } //Length: 297
	}

	public DataColumnMappingCollection() { }

	private DataColumnMapping Add(DataColumnMapping value) { }

	public override int Add(object value) { }

	private void AddEnumerableRange(IEnumerable values, bool doClone) { }

	public void AddRange(DataColumnMapping[] values) { }

	private void AddWithoutEvents(DataColumnMapping value) { }

	private List<DataColumnMapping> ArrayList() { }

	public override void Clear() { }

	private void ClearWithoutEvents() { }

	public override bool Contains(object value) { }

	public void CopyTo(DataColumnMapping[] array, int index) { }

	public override void CopyTo(Array array, int index) { }

	public override int get_Count() { }

	public DataColumnMapping get_Item(int index) { }

	private Type get_ItemType() { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static DataColumn GetDataColumn(DataColumnMappingCollection columnMappings, string sourceColumn, Type dataType, DataTable dataTable, MissingMappingAction mappingAction, MissingSchemaAction schemaAction) { }

	public override IEnumerator GetEnumerator() { }

	public override int IndexOf(string sourceColumn) { }

	public override int IndexOf(object value) { }

	public override void Insert(int index, object value) { }

	public void Insert(int index, DataColumnMapping value) { }

	private void RangeCheck(int index) { }

	public override void Remove(object value) { }

	public void Remove(DataColumnMapping value) { }

	public override void RemoveAt(int index) { }

	private void RemoveIndex(int index) { }

	private void Replace(int index, DataColumnMapping newValue) { }

	public void set_Item(int index, DataColumnMapping value) { }

	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	private override object System.Collections.ICollection.get_SyncRoot() { }

	private override bool System.Collections.IList.get_IsFixedSize() { }

	private override bool System.Collections.IList.get_IsReadOnly() { }

	private override object System.Collections.IList.get_Item(int index) { }

	private override void System.Collections.IList.set_Item(int index, object value) { }

	private void Validate(int index, DataColumnMapping value) { }

	internal void ValidateSourceColumn(int index, string value) { }

	private void ValidateType(object value) { }

}

