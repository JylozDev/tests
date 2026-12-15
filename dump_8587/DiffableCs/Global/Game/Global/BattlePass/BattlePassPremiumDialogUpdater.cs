namespace Game.Global.BattlePass;

public class BattlePassPremiumDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Boolean> <>9__1_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__1_1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public SkinCenterModel skinCenterModel; //Field offset: 0x10
		public InputHandlersManager inputHandlersManager; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

		internal CharacterSexDescription <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_1
	{
		public BattlePassPremiumDialogInputHandler inputHandler; //Field offset: 0x10
		public TooltipModel tooltipModel; //Field offset: 0x18
		public IDisposableContent<BattlePassPremiumDialogView> content; //Field offset: 0x20
		public <>c__DisplayClass1_0 CS$<>8__locals1; //Field offset: 0x28

		public <>c__DisplayClass1_1() { }

		internal void <.ctor>b__2() { }

	}

	private readonly IUpdater[] _updaters; //Field offset: 0x10

	public BattlePassPremiumDialogUpdater(GlobalModel globalModel, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, Func<Int32> getPoints, SkinCenterModel skinCenterModel, ICoinsReadonlyModel cryptoCoinsModel, ICoinsReadonlyModel coinsModel, INow now, IRoomConnection roomConnection, IRoomConnection buyCryptoRoomConnection, Func<LocalizedString> getShopActionsRestriction, GlobalScreenContent globalScreenContent, InputHandlersManager inputHandlersManager, InputActions inputActions, RectTransform parent, IRegisterDisposable registerDisposable) { }

	private static void CloseTooltip(TooltipModel tooltipModel) { }

	public override void Update() { }

}

