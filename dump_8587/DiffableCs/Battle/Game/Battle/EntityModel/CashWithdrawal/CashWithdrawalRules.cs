namespace Game.Battle.EntityModel.CashWithdrawal;

public static class CashWithdrawalRules
{
	internal enum ValidationResult : int
	{
		Available = 0,
		UnavailableByRole = 1,
		Disabled = 2,
		TraderIsBusy = 3,
		NotEnoughMoney = 4,
		NotEnoughSpace = 5,
		HasNotBankAccount = 6,
		UnavailableByKnocked = 7,
		DeadNpc = 8,
	}


	private static bool IsValidByContainer(INow now, LocationEventModel locationEventModel, LocationCashWithdrawalDescription locationCashWithdrawalDescription, IBattleEntitiesModel battleEntitiesModel, PlayerRoleDescription targetRole) { }

	public static ValidationResult ValidateWithdrawalCashAction(PlayerEntityModel player, LocationEventModel locationEventModel, LocationCashWithdrawalDescription locationCashWithdrawalDescription, IBattleEntitiesModel battleEntitiesModel, INow now) { }

}

