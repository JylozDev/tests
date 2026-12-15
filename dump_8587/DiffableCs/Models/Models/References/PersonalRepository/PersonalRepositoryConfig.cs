namespace Models.References.PersonalRepository;

[BinarySerializable]
public class PersonalRepositoryConfig
{
	[CompilerGenerated]
	private readonly InventoryItemType <AllowedItemType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <BaseLinesCount>k__BackingField; //Field offset: 0x14

	public InventoryItemType AllowedItemType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int BaseLinesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public PersonalRepositoryConfig(InventoryItemType allowedItemType, int baseLinesCount) { }

	[CompilerGenerated]
	public InventoryItemType get_AllowedItemType() { }

	[CompilerGenerated]
	public int get_BaseLinesCount() { }

}

