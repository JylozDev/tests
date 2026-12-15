namespace Models.Utils.Extensions;

public static class BattleCharacterStaminaExtensions
{

	public static ValueTuple<Int64, Int32, Boolean> ChangeDirection(BattleCharacterStaminaConfig config, long now, long directionChangeTs, int directionChangeAmount, bool decreaseDirection) { }

	public static void ChangeDirection(long now, BattleCharacterStaminaModel stamina) { }

	public static ValueTuple<Int64, Int32, Boolean> Clear() { }

	public static void Clear(BattleCharacterStaminaModel stamina) { }

	public static int GetAmount(BattleCharacterStaminaConfig config, long now, long directionChangeTs, int directionChangeAmount, bool decreaseDirection) { }

	public static int GetAmount(long now, BattleCharacterStaminaModel stamina) { }

	public static bool IsActive(long directionChangeTs) { }

	public static bool IsActive(BattleCharacterStaminaModel stamina) { }

}

