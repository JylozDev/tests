namespace Game.Global.BattlePass;

public class BattlePassRewardIndicatorUpdater : IUpdater
{
	private readonly BattlePassModel _battlePassModel; //Field offset: 0x10
	private readonly BattlePassAwardsModel _battlePassAwards; //Field offset: 0x18
	private readonly Func<Int32> _getPoints; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly NewContentIndicatorView _indicator; //Field offset: 0x30
	private readonly bool _showCount; //Field offset: 0x38
	private BattlePassDescription _battlePass; //Field offset: 0x40
	private int _claimedRewardsCount; //Field offset: 0x48
	private bool _isPremiumBought; //Field offset: 0x4C
	private bool _isMainRewardClaimed; //Field offset: 0x4D
	private int _points; //Field offset: 0x50
	private Nullable<Int32> _availableRewardsCount; //Field offset: 0x54

	public BattlePassRewardIndicatorUpdater(BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, Func<Int32> getPoints, INow now, NewContentIndicatorView indicator, bool showCount) { }

	private void SetAvailableRewardsCount(int count) { }

	public override void Update() { }

}

