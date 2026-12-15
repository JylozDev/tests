namespace Game.Battle.Bribe;

public static class BribeHintExtensions
{
	internal enum BribeHintState : int
	{
		Interactive = 0,
		NoBankAccount = 1,
		LimitReached = 2,
		NotEnoughMoney = 3,
	}


	public static BribeHintState GetHintState(BattleCharacterModel model) { }

}

