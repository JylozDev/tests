namespace Models.Models.BattleCharacterSlots;

public class BattleCharacterSlotsModel
{
	private readonly Dictionary<BattleCharacterSlotDescription, BattleCharacterSlotModel> _slots; //Field offset: 0x10
	[CompilerGenerated]
	private Dictionary<BattleCharacterSlotDescription, BattleCharacterSlotModel> <Slots>k__BackingField; //Field offset: 0x18

	public private Dictionary<BattleCharacterSlotDescription, BattleCharacterSlotModel> Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BattleCharacterSlotsModel(ReferenceMapData<BattleCharacterSlotDescription, BattleCharacterSlotData> charactersData) { }

	[CompilerGenerated]
	public Dictionary<BattleCharacterSlotDescription, BattleCharacterSlotModel> get_Slots() { }

	[CompilerGenerated]
	private void set_Slots(Dictionary<BattleCharacterSlotDescription, BattleCharacterSlotModel> value) { }

}

