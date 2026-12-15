namespace Game.Global.BattlePass;

public class BattlePassRewardsUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public SkinCenterShopPackPreviewModel previewModel; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal CharacterSexDescription <.ctor>b__0() { }

	}

	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly BattlePassModel _battlePassModel; //Field offset: 0x18
	private readonly BattlePassAwardsModel _battlePassAwards; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly BattlePassRewardsView _view; //Field offset: 0x30
	private readonly IUpdater[] _updaters; //Field offset: 0x38
	private readonly IUpdater[] _visibleUpdaters; //Field offset: 0x40
	private Nullable<Boolean> _isVisible; //Field offset: 0x48
	private BattlePassDescription _openedBattlePass; //Field offset: 0x50

	public BattlePassRewardsUpdater(SkinCenterDialogModel dialogModel, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, Func<Int32> getPoints, Func<Boolean> canBuyItemRewards, INow now, TooltipMiniModel tooltipMiniModel, UpdaterPool updaterPool, GlobalScreenContent globalScreenContent, BattlePassRewardsView view, IComponentInstantiateContent<BattlePassRewardView> rewardContent, IComponentInstantiateContent<BattlePassRewardsPageView> pageContent, IComponentInstantiateContent<BattlePassPageIndicatorView> pageIndicatorContent, IRegisterDisposable registerDisposable) { }

	private void Open() { }

	public override void Update() { }

	private void UpdateRewards() { }

}

