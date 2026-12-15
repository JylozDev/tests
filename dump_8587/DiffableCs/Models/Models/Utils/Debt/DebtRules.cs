namespace Models.Utils.Debt;

public static class DebtRules
{

	public static bool CanPay(int coins, DebtConfig config) { }

	public static bool HasImprisonmentYearsBonus(bool isDebtPaid, bool isBonusUsed) { }

	public static bool IsDebtActive(TutorialStepDescription tutorialStep, bool isDebtPaid, DebtConfig config) { }

	public static bool IsDebtCollector(LocationNpcDescription npc) { }

}

