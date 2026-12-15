namespace Models.Messages;

public class CheatJoinBattleRoomAsObserverMessage : Message
{
	private readonly IPrimitiveData<BattleModeDescription> _battleMode; //Field offset: 0x20
	private readonly IPrimitiveData<String> _roomId; //Field offset: 0x28

	public BattleModeDescription BattleMode
	{
		 get { } //Length: 181
	}

	public string RoomId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatJoinBattleRoomAsObserverMessage(BattleModeDescription battleMode, string roomId) { }

	public CheatJoinBattleRoomAsObserverMessage() { }

	public BattleModeDescription get_BattleMode() { }

	public string get_RoomId() { }

	public virtual string get_Type() { }

}

