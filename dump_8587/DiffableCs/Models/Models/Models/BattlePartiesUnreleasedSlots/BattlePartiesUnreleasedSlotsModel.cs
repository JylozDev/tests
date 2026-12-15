namespace Models.Models.BattlePartiesUnreleasedSlots;

public class BattlePartiesUnreleasedSlotsModel
{
	[CompilerGenerated]
	private readonly HashSet<String> <PartiesMarkedForCheck>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Dictionary<String, List`1<BattleCharacterSlotDescription>> <UnreleasedSlotsByParty>k__BackingField; //Field offset: 0x18

	public HashSet<String> PartiesMarkedForCheck
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<String, List`1<BattleCharacterSlotDescription>> UnreleasedSlotsByParty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattlePartiesUnreleasedSlotsModel() { }

	public void AddUnreleasedSlot(string partyId, BattleCharacterSlotDescription slot) { }

	[CompilerGenerated]
	public HashSet<String> get_PartiesMarkedForCheck() { }

	[CompilerGenerated]
	public Dictionary<String, List`1<BattleCharacterSlotDescription>> get_UnreleasedSlotsByParty() { }

}

