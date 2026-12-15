namespace Game.Global.BattlePass;

public class BattlePassRewardsPageViewUpdater : IUpdater
{
	private readonly BattlePassModel _battlePassModel; //Field offset: 0x10
	private readonly BattlePassAwardsModel _battlePassAwards; //Field offset: 0x18
	private readonly BattlePassRewardInfo _rewardInfo; //Field offset: 0x20
	private readonly int _pageIndex; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly BattlePassRewardsPageView _view; //Field offset: 0x38
	private BattlePassDescription _battlePass; //Field offset: 0x40
	private int _obtainedVersion; //Field offset: 0x48

	public BattlePassRewardsPageViewUpdater(BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, BattlePassRewardInfo rewardInfo, int pageIndex, INow now, BattlePassRewardsPageView view) { }

	private void SetProgress() { }

	private void SetSeason() { }

	public override void Update() { }

}

