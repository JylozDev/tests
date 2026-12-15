namespace Models.Messages;

public class CheatJoinRobberyRoomMessage : Message
{
	private readonly IPrimitiveData<String> _roomId; //Field offset: 0x20
	private readonly IPrimitiveData<LocationDescription> _location; //Field offset: 0x28
	private readonly IPrimitiveData<BattlePartyModeDescription> _battlePartyMode; //Field offset: 0x30

	public BattlePartyModeDescription BattlePartyMode
	{
		 get { } //Length: 70
	}

	public LocationDescription Location
	{
		 get { } //Length: 70
	}

	public string RoomId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatJoinRobberyRoomMessage(string roomId, LocationDescription location, BattlePartyModeDescription battlePartyMode) { }

	public CheatJoinRobberyRoomMessage() { }

	public BattlePartyModeDescription get_BattlePartyMode() { }

	public LocationDescription get_Location() { }

	public string get_RoomId() { }

	public virtual string get_Type() { }

}

