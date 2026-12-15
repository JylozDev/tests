namespace Game.Global.BattlePass;

public class BattlePassRewardsGroupViewUpdater : IUpdater
{
	private readonly BattlePassRewardsModel _rewardsModel; //Field offset: 0x10
	private readonly SkinCenterBattlePassModel _skinCenterBattlePassModel; //Field offset: 0x18
	private readonly SkinCenterBattlePassViewModel _skinCenterBattlePassViewModel; //Field offset: 0x20
	private readonly BattlePassRewardInfo _rewardInfo; //Field offset: 0x28
	private readonly BattlePassRewardType _type; //Field offset: 0x30
	private readonly int _pageIndex; //Field offset: 0x34
	private readonly INow _now; //Field offset: 0x38
	private readonly IComponentInstantiateContent<BattlePassRewardView> _rewardContent; //Field offset: 0x40
	private readonly RectTransform _container; //Field offset: 0x48
	private readonly List<IDisposableContent`1<BattlePassRewardView>> _rewardViews; //Field offset: 0x50
	private readonly List<BattlePassRewardId> _rewards; //Field offset: 0x58
	private BattlePassDescription _battlePass; //Field offset: 0x60
	private int _obtainedVersion; //Field offset: 0x68
	private int _points; //Field offset: 0x6C

	public BattlePassRewardsGroupViewUpdater(BattlePassRewardsModel rewardsModel, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassRewardInfo rewardInfo, BattlePassRewardType type, int pageIndex, INow now, IComponentInstantiateContent<BattlePassRewardView> rewardContent, RectTransform container, IRegisterDisposable registerDisposable) { }

	private void Clear() { }

	private SizeState GetSizeFittingPageContainer(BattlePassRewardId reward) { }

	private void Render() { }

	private void SetIndicators() { }

	private void SetObtained() { }

	public override void Update() { }

}

