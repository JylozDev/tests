namespace Models.References.Inventory;

[BinarySerializable]
public class ThrowableItemTypeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly long <Cooldown>k__BackingField; //Field offset: 0x20

	public long Cooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasCooldown
	{
		 get { } //Length: 9
	}

	public ThrowableItemTypeDescription(string id, int index, long cooldown) { }

	[CompilerGenerated]
	public long get_Cooldown() { }

	public bool get_HasCooldown() { }

}

