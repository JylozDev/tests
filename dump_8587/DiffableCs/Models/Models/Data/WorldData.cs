namespace Models.Data;

public class WorldData : CompositeData
{
	[CompilerGenerated]
	private readonly ReferenceMapData<BattleCharacterSlotDescription, BattleCharacterSlotData> <BattleCharacterSlots>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ChatMessagesData <Chat>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <DisconnectDueToPlayersCountTs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly RandomLootObjectItemsData <RandomLootObjectItems>k__BackingField; //Field offset: 0x38

	public ReferenceMapData<BattleCharacterSlotDescription, BattleCharacterSlotData> BattleCharacterSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ChatMessagesData Chat
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> DisconnectDueToPlayersCountTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RandomLootObjectItemsData RandomLootObjectItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WorldData(ReferenceMapData<BattleCharacterSlotDescription, BattleCharacterSlotData> characterSlots, LocationDescription location, BattleModeDescription battleMode) { }

	[CompilerGenerated]
	public ReferenceMapData<BattleCharacterSlotDescription, BattleCharacterSlotData> get_BattleCharacterSlots() { }

	[CompilerGenerated]
	public ChatMessagesData get_Chat() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_DisconnectDueToPlayersCountTs() { }

	[CompilerGenerated]
	public RandomLootObjectItemsData get_RandomLootObjectItems() { }

}

