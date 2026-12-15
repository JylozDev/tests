namespace Models.Models.BattlePass;

public class BattlePassModel
{
	private readonly BattlePassesData _data; //Field offset: 0x10

	public BattlePassModel(BattlePassesData data) { }

	public void ClaimFreeReward(BattlePassDescription description, int rewardIndex) { }

	public void ClaimMainReward(BattlePassDescription description) { }

	public void ClaimPremiumReward(BattlePassDescription description, int rewardIndex) { }

	public void ClaimRepeatableReward(BattlePassDescription description) { }

	public void Clear() { }

	public int GetClaimedRepeatableRewardsCount(BattlePassDescription description) { }

	public int GetClaimedRewardsCount(BattlePassDescription description) { }

	private BattlePassData GetData(BattlePassDescription description) { }

	public bool IsFreeRewardClaimed(BattlePassDescription description, int rewardIndex) { }

	public bool IsMainRewardClaimed(BattlePassDescription description) { }

	public bool IsPremiumBought(BattlePassDescription description) { }

	public bool IsPremiumRewardClaimed(BattlePassDescription description, int rewardIndex) { }

	public void SetPremiumBought(BattlePassDescription description) { }

}

