namespace Models.Models.BattleEOS;

public class BattleEOSModel
{
	private readonly IPrimitiveData<Boolean> _isRequesting; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _updateRoomTokenCooldownEndTs; //Field offset: 0x18
	private readonly IPrimitiveData<String> _clientBaseUrl; //Field offset: 0x20
	private readonly IPrimitiveData<String> _roomToken; //Field offset: 0x28

	public string ClientBaseUrl
	{
		 get { } //Length: 70
		 set { } //Length: 12
	}

	public bool IsRequesting
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public string RoomToken
	{
		 get { } //Length: 70
		 set { } //Length: 12
	}

	public long UpdateRoomTokenCooldownEndTs
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public BattleEOSModel(IPrimitiveData<Boolean> isRequesting, IPrimitiveData<Int64> updateRoomTokenCooldownEndTs, IPrimitiveData<String> clientBaseUrl, IPrimitiveData<String> roomToken) { }

	public string get_ClientBaseUrl() { }

	public bool get_IsRequesting() { }

	public string get_RoomToken() { }

	public long get_UpdateRoomTokenCooldownEndTs() { }

	public void set_ClientBaseUrl(string value) { }

	public void set_IsRequesting(bool value) { }

	public void set_RoomToken(string value) { }

	public void set_UpdateRoomTokenCooldownEndTs(long value) { }

}

