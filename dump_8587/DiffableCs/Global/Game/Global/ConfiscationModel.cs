namespace Game.Global;

public class ConfiscationModel
{
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x10

	public bool CanShowPopup
	{
		 get { } //Length: 29
	}

	public long GetLastShowNotificationTime
	{
		 get { } //Length: 29
	}

	public long GetLastShowPopupTime
	{
		 get { } //Length: 29
	}

	public int LastRealmId
	{
		 get { } //Length: 29
		 set { } //Length: 30
	}

	public ConfiscationModel(PlayerPrefsModel playerPrefsModel) { }

	public bool get_CanShowPopup() { }

	public long get_GetLastShowNotificationTime() { }

	public long get_GetLastShowPopupTime() { }

	public int get_LastRealmId() { }

	public void set_LastRealmId(int value) { }

	public void SetLastShowNotificationTime(long time) { }

	public void SetLastShowPopupTime(long time) { }

	public void SetSkipConfiscationPopup(bool skip) { }

}

