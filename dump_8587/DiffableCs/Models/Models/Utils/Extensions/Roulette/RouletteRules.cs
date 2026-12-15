namespace Models.Utils.Extensions.Roulette;

[Extension]
public static class RouletteRules
{
	public const int AnalyticsGroupCount = 5; //Field offset: 0x0
	private static readonly SmallItemSlotsSearchResult _smallItemSlotsSearchResult; //Field offset: 0x0
	private static readonly Boolean[] _inventoryMask; //Field offset: 0x8

	private static RouletteRules() { }

	public static void AddChipItems(IInventoryModel inventoryModel, RouletteChipDescription chipDescription, SmallItemSlotsSearchResult searchResult) { }

	public static void AddChipsToInventory(BattleCharacterModel battleCharacter, Span<Int32> chipsReward, bool withNotification, out int restReward) { }

	private static int CalculateChipsValue(in Span<Int32>& betValues) { }

	private static int CalculateReward(RouletteBetDescription betDescription, in Span<Int32>& betValues) { }

	public static void CalculateRewards(RouletteModel model, HashSet<RouletteBetDescription> winningBets, Dictionary<Int32, Int32> rewardByCharacter) { }

	public static bool CanBuyChips(IInventoryModel inventory, RouletteChipDescription chipDescription, int amount, out InventorySearchResult paySearchResult, out SmallItemSlotsSearchResult searchResult) { }

	public static bool CanSellChips(IInventoryModel inventory, RouletteChipDescription chipDescription, int amount, out InventorySearchResult paySearchResult, out SmallItemSlotsSearchResult searchResult) { }

	public static bool CheckBetLimit(int characterId, RouletteModel model, RouletteBetDescription betDescription, RouletteChipDescription chipDescription, int amount) { }

	private static bool CheckBetValueAndChipAmount(int value, int amount) { }

	public static bool CheckPickupChipsToInventory(IInventoryModel inventoryModel, in Span<Int32>& betValues) { }

	public static void ConvertToChips(int value, Span<Int32> chipValues) { }

	public static void DecUnpickedReward(BattleCharacterModel battleCharacter, int requestedReward) { }

	private static int GetAnalyticsGroupIndex(RouletteBetDescription betDescription) { }

	public static void GetBetGroupValues(int characterId, RouletteModel model, Span<Int32> betGroupValues) { }

	public static int GetUnpickedReward(BattleCharacterModel battleCharacter) { }

	[Extension]
	public static bool HasBets(RouletteModel model) { }

	public static bool HasEnoughReward(BattleCharacterModel battleCharacter, int requestedReward) { }

	public static bool HasSpaceForAnyReward(IInventoryModel inventoryModel, in Span<Int32>& chipValues) { }

	public static bool HasUnpickedReward(BattleCharacterModel battleCharacter) { }

	[Extension]
	public static bool IsPhaseFinished(RouletteModel model, long now) { }

	public static RoulettePhaseDescription NextPhase(RoulettePhaseDescription phase) { }

	public static void SetUnpickedReward(BattleCharacterModel battleCharacter, int reward) { }

	public static bool TryFindInventorySlotsForChip(int amount, IInventoryModel inventoryModel, RouletteChipDescription chipDescription, out SmallItemSlotsSearchResult smallItemSlotsSearchResult) { }

}

