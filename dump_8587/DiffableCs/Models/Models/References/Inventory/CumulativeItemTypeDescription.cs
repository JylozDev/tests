namespace Models.References.Inventory;

[BinarySerializable]
public class CumulativeItemTypeDescription : EnumItem
{
	[CompilerGenerated]
	private readonly bool <RequiresAuthority>k__BackingField; //Field offset: 0x20

	public bool RequiresAuthority
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CumulativeItemTypeDescription(string id, int index, bool requiresAuthority) { }

	[CompilerGenerated]
	public bool get_RequiresAuthority() { }

}

