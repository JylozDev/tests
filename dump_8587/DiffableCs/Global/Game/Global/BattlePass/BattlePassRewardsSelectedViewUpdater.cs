namespace Game.Global.BattlePass;

public class BattlePassRewardsSelectedViewUpdater : IUpdater
{
	private readonly BattlePassModel _battlePassModel; //Field offset: 0x10
	private readonly BattlePassAwardsModel _battlePassAwards; //Field offset: 0x18
	private readonly BattlePassRewardsModel _rewardsModel; //Field offset: 0x20
	private readonly Func<Boolean> _canBuyItemRewards; //Field offset: 0x28
	private readonly BattlePassRewardInfo _rewardInfo; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38
	private readonly BattlePassRewardsView _view; //Field offset: 0x40
	private BattlePassDescription _battlePass; //Field offset: 0x48
	private BattlePassRewardId _reward; //Field offset: 0x50
	private CharacterSexDescription _sex; //Field offset: 0x58
	private int _obtainedVersion; //Field offset: 0x60
	private int _points; //Field offset: 0x64
	private bool _isItemRewardsBuyable; //Field offset: 0x68

	public BattlePassRewardsSelectedViewUpdater(BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, BattlePassRewardsModel rewardsModel, Func<Boolean> canBuyItemRewards, BattlePassRewardInfo rewardInfo, INow now, BattlePassRewardsView view) { }

	private static PriceState GetPriceState(BattlePassRewardRestriction restriction) { }

	private void SetInfo() { }

	private void SetState() { }

	public override void Update() { }

}

