namespace Models.Utils.Extensions.HoldingCell;

public static class HoldingCellsExtensions
{

	public static HoldingCellModel GetHoldingCell(WorldEntitiesModel worldEntitiesModel) { }

	public static bool IsBattleCharacterDetained(BattleCharacterHoldingCellModel battleCharacterHoldingCell) { }

	public static bool IsBattleCharacterDetained(long holdingCellReleaseTs) { }

	public static bool IsBattleCharacterReadyForRelease(BattleCharacterHoldingCellModel battleCharacterHoldingCell, long now) { }

	public static void SetBattleCharacterDetained(BattleCharacterHoldingCellModel battleCharacterHoldingCell, long now) { }

	public static void SetBattleCharacterReleased(BattleCharacterHoldingCellModel battleCharacterHoldingCell) { }

}

