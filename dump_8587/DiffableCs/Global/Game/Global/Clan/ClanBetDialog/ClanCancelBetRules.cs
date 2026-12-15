namespace Game.Global.Clan.ClanBetDialog;

public static class ClanCancelBetRules
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClanRankDescription, Boolean> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <OpenConfirmCancellationDialog>b__0_0(ClanRankDescription rank) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public ClanModel clanModel; //Field offset: 0x10
		public ClanBattleBetModel betModel; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		internal bool <OpenConfirmCancellationDialog>g__CanCancelBet|1() { }

	}


	public static void OpenConfirmCancellationDialog(ClanModel clanModel, ClanBattleBetModel betModel, ModalDialogModel modalDialogModel, InputActions inputActions, ClanLocalization localization, PersonalNotificationModel notificationModel, Action onApplyClick) { }

}

