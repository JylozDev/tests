namespace Game.Global.BattlePass;

public class BattlePassPremiumDialogCloseUpdater : IUpdater
{
	private readonly BattlePassPremiumDialogModel _dialogModel; //Field offset: 0x10
	private readonly BattlePassModel _battlePassModel; //Field offset: 0x18
	private readonly BattlePassAwardsModel _battlePassAwards; //Field offset: 0x20
	private readonly BattlePassRewardInfo _rewardInfo; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private BattlePassDescription _battlePass; //Field offset: 0x38
	private int _obtainedVersion; //Field offset: 0x40

	public BattlePassPremiumDialogCloseUpdater(BattlePassPremiumDialogModel dialogModel, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, BattlePassRewardInfo rewardInfo, INow now) { }

	public override void Update() { }

}

