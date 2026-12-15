namespace Models.Messages.BattlePass;

public class ClaimBattlePassMainRewardMessage : Message
{
	private readonly IPrimitiveData<BattlePassDescription> _battlePass; //Field offset: 0x20

	public BattlePassDescription BattlePass
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ClaimBattlePassMainRewardMessage(BattlePassDescription battlePass) { }

	public ClaimBattlePassMainRewardMessage() { }

	public BattlePassDescription get_BattlePass() { }

	public virtual string get_Type() { }

}

