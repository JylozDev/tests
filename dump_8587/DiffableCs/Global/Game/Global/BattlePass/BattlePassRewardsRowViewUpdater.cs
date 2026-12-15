namespace Game.Global.BattlePass;

public class BattlePassRewardsRowViewUpdater : IUpdater
{
	private readonly BattlePassRewardInfo _rewardInfo; //Field offset: 0x10
	private readonly Action<BattlePassDescription, List`1<BattlePassRewardId>> _fillRewards; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly int _capacity; //Field offset: 0x28
	private readonly bool _isObtainedLast; //Field offset: 0x2C
	private readonly bool _isAmountVisible; //Field offset: 0x2D
	private readonly bool _isHighlighted; //Field offset: 0x2E
	private readonly bool _isClickable; //Field offset: 0x2F
	private readonly ClickableItemsModel<BattlePassRewardId> _rewardButtons; //Field offset: 0x30
	private readonly ClickableItemsModel<BattlePassRewardId> _moreRewardsButtons; //Field offset: 0x38
	private readonly PointerButtonsItemModel _tooltipItems; //Field offset: 0x40
	private readonly IComponentInstantiateContent<BattlePassRewardView> _rewardContent; //Field offset: 0x48
	private readonly IComponentInstantiateContent<BattlePassMoreRewardsView> _moreRewardsContent; //Field offset: 0x50
	private readonly RectTransform _container; //Field offset: 0x58
	private readonly List<BattlePassRewardId> _rewards; //Field offset: 0x60
	private readonly List<BattlePassRewardId> _orderedRewards; //Field offset: 0x68
	private readonly List<BattlePassRewardId> _shownRewards; //Field offset: 0x70
	private readonly List<IDisposableContent`1<BattlePassRewardView>> _views; //Field offset: 0x78
	private BattlePassDescription _battlePass; //Field offset: 0x80
	private int _obtainedVersion; //Field offset: 0x88
	private int _obtainedCount; //Field offset: 0x8C
	private int _indicatorsObtainedVersion; //Field offset: 0x90
	private int _indicatorsPoints; //Field offset: 0x94
	private IDisposableContent<BattlePassMoreRewardsView> _moreRewards; //Field offset: 0x98
	private BattlePassRewardId _moreRewardsReward; //Field offset: 0xA0
	private bool _isMoreRewardsButtonAdded; //Field offset: 0xA8

	public BattlePassRewardsRowViewUpdater(BattlePassRewardInfo rewardInfo, Action<BattlePassDescription, List`1<BattlePassRewardId>> fillRewards, INow now, int capacity, bool isObtainedLast, bool isAmountVisible, bool isHighlighted, bool isClickable, ClickableItemsModel<BattlePassRewardId> rewardButtons, ClickableItemsModel<BattlePassRewardId> moreRewardsButtons, PointerButtonsItemModel tooltipItems, IComponentInstantiateContent<BattlePassRewardView> rewardContent, IComponentInstantiateContent<BattlePassMoreRewardsView> moreRewardsContent, RectTransform container, IRegisterDisposable registerDisposable) { }

	private void Clear() { }

	private void FillOrderedRewards() { }

	private void FillShownRewards() { }

	private int GetObtainedCount() { }

	private bool IsIndicatorsChanged() { }

	private bool IsObtained(BattlePassRewardId reward) { }

	private bool IsObtainedCountChanged() { }

	private void Render() { }

	private void SetIndicators() { }

	public override void Update() { }

}

