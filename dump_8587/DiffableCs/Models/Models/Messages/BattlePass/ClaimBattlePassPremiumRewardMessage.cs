namespace Models.Messages.BattlePass;

public class ClaimBattlePassPremiumRewardMessage : Message
{
	private readonly IPrimitiveData<BattlePassDescription> _battlePass; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _rewardIndex; //Field offset: 0x28

	public BattlePassDescription BattlePass
	{
		 get { } //Length: 70
	}

	public int RewardIndex
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ClaimBattlePassPremiumRewardMessage(BattlePassDescription battlePass, int rewardIndex) { }

	public ClaimBattlePassPremiumRewardMessage() { }

	public BattlePassDescription get_BattlePass() { }

	public int get_RewardIndex() { }

	public virtual string get_Type() { }

}

