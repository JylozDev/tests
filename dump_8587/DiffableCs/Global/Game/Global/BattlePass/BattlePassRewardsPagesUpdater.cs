namespace Game.Global.BattlePass;

public class BattlePassRewardsPagesUpdater : IUpdater
{
	private const float _scrollSmoothTime = 0,12; //Field offset: 0x0
	private const float _rubberBandCoefficient = 0,55; //Field offset: 0x0
	private const float _scrollStopDistance = 0,5; //Field offset: 0x0
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly BattlePassModel _battlePassModel; //Field offset: 0x18
	private readonly BattlePassAwardsModel _battlePassAwards; //Field offset: 0x20
	private readonly BattlePassRewardsModel _rewardsModel; //Field offset: 0x28
	private readonly SkinCenterBattlePassModel _skinCenterBattlePassModel; //Field offset: 0x30
	private readonly SkinCenterBattlePassViewModel _skinCenterBattlePassViewModel; //Field offset: 0x38
	private readonly BattlePassRewardInfo _rewardInfo; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48
	private readonly TooltipMiniModel _tooltipMiniModel; //Field offset: 0x50
	private readonly UpdaterPool _updaterPool; //Field offset: 0x58
	private readonly BattlePassViewDescriptions _viewDescriptions; //Field offset: 0x60
	private readonly IComponentInstantiateContent<BattlePassRewardsPageView> _pageContent; //Field offset: 0x68
	private readonly IComponentInstantiateContent<BattlePassPageIndicatorView> _indicatorContent; //Field offset: 0x70
	private readonly IComponentInstantiateContent<BattlePassRewardView> _rewardContent; //Field offset: 0x78
	private readonly BattlePassRewardsView _view; //Field offset: 0x80
	private readonly List<IDisposableContent`1<BattlePassRewardsPageView>> _pages; //Field offset: 0x88
	private readonly List<IDisposableContent`1<BattlePassPageIndicatorView>> _indicators; //Field offset: 0x90
	private readonly List<IUpdater> _updaters; //Field offset: 0x98
	private readonly List<IUpdater> _tooltipUpdaters; //Field offset: 0xA0
	private BattlePassDescription _battlePass; //Field offset: 0xA8
	private RegisterDisposable _pagesDisposable; //Field offset: 0xB0
	private float _scrollVelocity; //Field offset: 0xB8
	private bool _wasDragging; //Field offset: 0xBC
	private float _dragStartPosition; //Field offset: 0xC0

	public BattlePassRewardsPagesUpdater(SkinCenterDialogModel dialogModel, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, BattlePassRewardsModel rewardsModel, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassRewardInfo rewardInfo, INow now, TooltipMiniModel tooltipMiniModel, UpdaterPool updaterPool, BattlePassViewDescriptions viewDescriptions, IComponentInstantiateContent<BattlePassRewardsPageView> pageContent, IComponentInstantiateContent<BattlePassPageIndicatorView> indicatorContent, IComponentInstantiateContent<BattlePassRewardView> rewardContent, BattlePassRewardsView view, IRegisterDisposable registerDisposable) { }

	private void AddTooltipUpdaters(BattlePassRewardsPageView lastPage) { }

	private float ApplyRubberBand(float position) { }

	private void Clear() { }

	private float GetRubberBandOffset(float overflow) { }

	private float GetTargetScrollPosition() { }

	private void Render() { }

	private void ScrollToSelectedReward(BattlePassDescription battlePass) { }

	public override void Update() { }

	private void UpdateIndicators() { }

	private void UpdateScroll() { }

}

