namespace Models.ClientNotification.ClientNotificationData;

public class RouletteWinnerData : CompositeData
{
	private readonly IPrimitiveData<Int32> _characterEntityId; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _reward; //Field offset: 0x28

	public int CharacterEntityId
	{
		 get { } //Length: 70
	}

	public int Reward
	{
		 get { } //Length: 70
	}

	public RouletteWinnerData() { }

	public int get_CharacterEntityId() { }

	public int get_Reward() { }

	public void Set(int characterEntityId, int reward) { }

}

