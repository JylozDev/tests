namespace System.Data.Common;

[DefaultMember("Item")]
[ListBindable(False)]
public sealed class DataTableMappingCollection : MarshalByRefObject
{
	private List<DataTableMapping> _items; //Field offset: 0x18

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public override int Count
	{
		 get { } //Length: 65
	}

	public override int get_Count() { }

	public override int IndexOf(string sourceTable) { }

	internal void ValidateSourceTable(int index, string value) { }

}

