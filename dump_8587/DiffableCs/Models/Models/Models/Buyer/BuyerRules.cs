namespace Models.Models.Buyer;

public static class BuyerRules
{

	public static void CalculateCashAmounts(int amount, float playerModifier, float battleModifier, out float bonusModifier, out int bonusCashAmount, out int totalCashAmount) { }

	public static bool CanInteractWithBuyerBySector(SectorDescription locationSector, SectorDescription playerSelfSector) { }

	public static bool CanMoveItemToBuyerInventory(InventoryItemDescription item) { }

	public static float GetBonusModifier(float playerModifier, float battleModifier) { }

	public static int GetCashAmountByModifier(int amount, float modifier) { }

	public static float GetLocationSellAdditiveModifier(SectorDescription sectorDescription, LocationDescription location, RealmVersion realmVersion) { }

	public static float GetPlayerSellAdditiveModifier(BattleCharacterModel battleCharacter) { }

}

