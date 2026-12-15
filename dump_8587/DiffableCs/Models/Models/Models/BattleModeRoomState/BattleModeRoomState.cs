namespace Models.Models.BattleModeRoomState;

public class BattleModeRoomState : IBattleModeRoomState
{
	private readonly BattleModeDescription _targetBattleMode; //Field offset: 0x10
	private readonly IPrimitiveData<BattleModeDescription> _battleModeData; //Field offset: 0x18
	private readonly IPrimitiveData<UserBattleStateDescription> _battleStateData; //Field offset: 0x20

	public override bool IsActive
	{
		 get { } //Length: 199
	}

	public override UserBattleStateDescription State
	{
		 get { } //Length: 393
	}

	public BattleModeRoomState(BattleModeDescription targetBattleMode, IPrimitiveData<BattleModeDescription> battleModeData, IPrimitiveData<UserBattleStateDescription> battleStateData) { }

	public override bool get_IsActive() { }

	public override UserBattleStateDescription get_State() { }

}

