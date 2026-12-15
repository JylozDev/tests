namespace Game.Global.BattlePass;

public class BattlePassBannerUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public SkinCenterModel skinCenterModel; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal CharacterSexDescription <.ctor>b__0() { }

	}

	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly BattlePassBannerView _view; //Field offset: 0x18
	private readonly IUpdater[] _updaters; //Field offset: 0x20
	private Nullable<Boolean> _isVisible; //Field offset: 0x28

	public BattlePassBannerUpdater(SkinCenterDialogModel dialogModel, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, BattlePassContentLoadingModel battlePassContentLoadingModel, Func<Int32> getPoints, SkinCenterModel skinCenterModel, INow now, TooltipMiniModel tooltipMiniModel, UpdaterPool updaterPool, GlobalScreenContent globalScreenContent, BattlePassBannerView view, IComponentInstantiateContent<BattlePassRewardView> rewardContent, IComponentInstantiateContent<BattlePassMoreRewardsView> moreRewardsContent, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

