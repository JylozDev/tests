namespace System.Data.Common;

[DefaultMember("Item")]
internal sealed class DataRecordInternal : DbDataRecord, ICustomTypeDescriptor
{
	private SchemaInfo[] _schemaInfo; //Field offset: 0x10
	private Object[] _values; //Field offset: 0x18
	private PropertyDescriptorCollection _propertyDescriptors; //Field offset: 0x20
	private FieldNameLookup _fieldNameLookup; //Field offset: 0x28

	public virtual int FieldCount
	{
		 get { } //Length: 26
	}

	public virtual object Item
	{
		 get { } //Length: 20
	}

	internal DataRecordInternal(SchemaInfo[] schemaInfo, Object[] values, PropertyDescriptorCollection descriptors, FieldNameLookup fieldNameLookup) { }

	public virtual int get_FieldCount() { }

	public virtual object get_Item(int i) { }

	public virtual string GetDataTypeName(int i) { }

	public virtual Type GetFieldType(int i) { }

	public virtual string GetName(int i) { }

	public virtual object GetValue(int i) { }

	public virtual int GetValues(Object[] values) { }

	private override AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes() { }

	private override string System.ComponentModel.ICustomTypeDescriptor.GetClassName() { }

	private override string System.ComponentModel.ICustomTypeDescriptor.GetComponentName() { }

	private override TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

	private override EventDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultEvent() { }

	private override PropertyDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultProperty() { }

	private override object System.ComponentModel.ICustomTypeDescriptor.GetEditor(Type editorBaseType) { }

	private override EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents() { }

	private override EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents(Attribute[] attributes) { }

	private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

	private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

	private override object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

}

