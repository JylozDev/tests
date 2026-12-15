namespace Models.Messages;

public class ForceExitBattleMessage : Message
{
	private readonly IPrimitiveData<UserTargetBattleDescription> _targetBattle; //Field offset: 0x20

	public UserTargetBattleDescription TargetBattle
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ForceExitBattleMessage(UserTargetBattleDescription targetBattle) { }

	public ForceExitBattleMessage() { }

	public UserTargetBattleDescription get_TargetBattle() { }

	public virtual string get_Type() { }

}

