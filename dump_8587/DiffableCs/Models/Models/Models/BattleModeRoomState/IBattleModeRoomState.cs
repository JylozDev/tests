namespace Models.Models.BattleModeRoomState;

public interface IBattleModeRoomState
{

	public bool IsActive
	{
		 get { } //Length: 0
	}

	public UserBattleStateDescription State
	{
		 get { } //Length: 0
	}

	public bool get_IsActive() { }

	public UserBattleStateDescription get_State() { }

}

