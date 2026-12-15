namespace Models.References.Location;

[BinarySerializable]
public class LocationCharacterSlotsDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <SlotsCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReadOnlyEnum<BattleCharacterSlotDescription> <Slots>k__BackingField; //Field offset: 0x28

	public ReadOnlyEnum<BattleCharacterSlotDescription> Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int SlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public LocationCharacterSlotsDescription(string id, int index, int slotsCount) { }

	[CompilerGenerated]
	public ReadOnlyEnum<BattleCharacterSlotDescription> get_Slots() { }

	[CompilerGenerated]
	public int get_SlotsCount() { }

}

