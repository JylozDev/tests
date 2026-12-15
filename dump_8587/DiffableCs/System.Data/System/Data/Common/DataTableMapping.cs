namespace System.Data.Common;

[TypeConverter(typeof(DataTableMappingConverter))]
public sealed class DataTableMapping : MarshalByRefObject, ICloneable
{
	public sealed class DataTableMappingConverter : ExpandableObjectConverter
	{

		public DataTableMappingConverter() { }

		public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

		public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	}

	private DataTableMappingCollection _parent; //Field offset: 0x18
	private DataColumnMappingCollection _columnMappings; //Field offset: 0x20
	private string _dataSetTableName; //Field offset: 0x28
	private string _sourceTableName; //Field offset: 0x30

	[DesignerSerializationVisibility(DesignerSerializationVisibility::Content (2))]
	public DataColumnMappingCollection ColumnMappings
	{
		 get { } //Length: 106
	}

	[DefaultValue(null)]
	public override string DataSetTable
	{
		 get { } //Length: 27
		 set { } //Length: 13
	}

	internal DataTableMappingCollection Parent
	{
		internal get { } //Length: 5
	}

	[DefaultValue(null)]
	public override string SourceTable
	{
		 get { } //Length: 27
		 set { } //Length: 464
	}

	public DataTableMapping() { }

	public DataTableMapping(string sourceTable, string dataSetTable, DataColumnMapping[] columnMappings) { }

	public DataColumnMappingCollection get_ColumnMappings() { }

	public override string get_DataSetTable() { }

	internal DataTableMappingCollection get_Parent() { }

	public override string get_SourceTable() { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public DataColumn GetDataColumn(string sourceColumn, Type dataType, DataTable dataTable, MissingMappingAction mappingAction, MissingSchemaAction schemaAction) { }

	public override void set_DataSetTable(string value) { }

	public override void set_SourceTable(string value) { }

	private override object System.ICloneable.Clone() { }

	public virtual string ToString() { }

}

