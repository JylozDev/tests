namespace System.Data.Common;

[DefaultMember("Item")]
public abstract class DbDataRecord : ICustomTypeDescriptor, IDataRecord
{

	public abstract int FieldCount
	{
		 get { } //Length: 0
	}

	public abstract object Item
	{
		 get { } //Length: 0
	}

	protected DbDataRecord() { }

	public abstract int get_FieldCount() { }

	public abstract object get_Item(int i) { }

	public abstract string GetDataTypeName(int i) { }

	public abstract Type GetFieldType(int i) { }

	public abstract string GetName(int i) { }

	public abstract object GetValue(int i) { }

	public abstract int GetValues(Object[] values) { }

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

