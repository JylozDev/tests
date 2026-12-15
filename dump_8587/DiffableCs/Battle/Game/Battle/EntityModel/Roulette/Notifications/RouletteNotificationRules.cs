namespace Game.Battle.EntityModel.Roulette.Notifications;

public static class RouletteNotificationRules
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"characterId", "reward"})]
		public static Comparison<ValueTuple`2<Int32, Int32>> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <SendWinnersNotification>b__1_0(ValueTuple<Int32, Int32> a, ValueTuple<Int32, Int32> b) { }

	}


	public static string GetCharacterNameWithTag(int characterId, BattleModel battleModel, GlobalModel globalModel, LocalizedString nameWithTagLabel) { }

	public static void SendWinnersNotification(IReadOnlyCollection<ValueTuple`2<Int32, Int32>> winners, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent) { }

	public static void SendWinningNumberNotification(int winningNumber, GlobalNotificationModel globalNotificationModel, BattleModel battleModel) { }

}

