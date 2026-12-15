namespace Models.References.Inventory;

[BinarySerializable]
public class HealItemDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <Health>k__BackingField; //Field offset: 0x20

	public int Health
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public HealItemDescription(string id, int index, int health) { }

	[CompilerGenerated]
	public int get_Health() { }

}

