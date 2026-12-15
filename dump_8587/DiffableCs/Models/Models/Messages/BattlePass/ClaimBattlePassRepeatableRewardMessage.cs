namespace Models.Messages.BattlePass;

public class ClaimBattlePassRepeatableRewardMessage : Message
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

	public ClaimBattlePassRepeatableRewardMessage(BattlePassDescription battlePass) { }

	public ClaimBattlePassRepeatableRewardMessage() { }

	public BattlePassDescription get_BattlePass() { }

	public virtual string get_Type() { }

}

