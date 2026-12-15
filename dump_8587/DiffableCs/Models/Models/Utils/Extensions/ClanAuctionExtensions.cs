namespace Models.Utils.Extensions;

public static class ClanAuctionExtensions
{
	[CompilerGenerated]
	private sealed class <>c__0
	{
		public static readonly <>c__0<T> <>9; //Field offset: 0x0
		public static Func<ClanBattleBetModel`1<T>, Boolean> <>9__0_0; //Field offset: 0x0
		public static Func<ClanBattleAppointmentModel`1<T>, Boolean> <>9__0_1; //Field offset: 0x0

		private static <>c__0`1() { }

		public <>c__0`1() { }

		internal bool <IsClanParticipatingInAuctionOrHasItems>b__0_0(ClanBattleBetModel<T> betModel) { }

		internal bool <IsClanParticipatingInAuctionOrHasItems>b__0_1(ClanBattleAppointmentModel<T> appointmentModel) { }

	}


	public static bool IsClanParticipatingInAuctionOrHasItems(ClanBattleBetsModel<T> bets, ClanBattleAppointmentsModel<T> appointments, IOwnedClanConquestItemsModel<T> ownedItems, ClanBattleBetProcessModel<T> clanModelClanBattleObjectBetProcess) { }

}

