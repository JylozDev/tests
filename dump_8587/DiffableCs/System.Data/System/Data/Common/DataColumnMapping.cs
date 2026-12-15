namespace System.Data.Common;

[TypeConverter(typeof(DataColumnMappingConverter))]
public sealed class DataColumnMapping : MarshalByRefObject, ICloneable
{
	public sealed class DataColumnMappingConverter : ExpandableObjectConverter
	{

		public DataColumnMappingConverter() { }

		public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

		public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	}

	private DataColumnMappingCollection _parent; //Field offset: 0x18
	private string _dataSetColumnName; //Field offset: 0x20
	private string _sourceColumnName; //Field offset: 0x28

	[DefaultValue(null)]
	public override string DataSetColumn
	{
		 get { } //Length: 27
		 set { } //Length: 13
	}

	internal DataColumnMappingCollection Parent
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[DefaultValue(null)]
	public override string SourceColumn
	{
		 get { } //Length: 27
		 set { } //Length: 217
	}

	public DataColumnMapping() { }

	public DataColumnMapping(string sourceColumn, string dataSetColumn) { }

	internal static DataColumn CreateDataColumnBySchemaAction(string sourceColumn, string dataSetColumn, DataTable dataTable, Type dataType, MissingSchemaAction schemaAction) { }

	public override string get_DataSetColumn() { }

	internal DataColumnMappingCollection get_Parent() { }

	public override string get_SourceColumn() { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public DataColumn GetDataColumnBySchemaAction(DataTable dataTable, Type dataType, MissingSchemaAction schemaAction) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static DataColumn GetDataColumnBySchemaAction(string sourceColumn, string dataSetColumn, DataTable dataTable, Type dataType, MissingSchemaAction schemaAction) { }

	public override void set_DataSetColumn(string value) { }

	internal void set_Parent(DataColumnMappingCollection value) { }

	public override void set_SourceColumn(string value) { }

	private override object System.ICloneable.Clone() { }

	public virtual string ToString() { }

}

