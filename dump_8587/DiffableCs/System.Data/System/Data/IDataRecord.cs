namespace System.Data;

[DefaultMember("Item")]
public interface IDataRecord
{

	public int FieldCount
	{
		 get { } //Length: 0
	}

	public object Item
	{
		 get { } //Length: 0
	}

	public int get_FieldCount() { }

	public object get_Item(int i) { }

	public string GetDataTypeName(int i) { }

	public Type GetFieldType(int i) { }

	public string GetName(int i) { }

	public int GetValues(Object[] values) { }

}

