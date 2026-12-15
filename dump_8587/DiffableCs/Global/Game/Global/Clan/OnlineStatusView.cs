namespace Game.Global.Clan;

public class OnlineStatusView : MonoBehaviour
{
	[SerializeField]
	private StateGroup _isOnline; //Field offset: 0x20
	[SerializeField]
	private TextMeshProUGUI _onlineLocationDefaultName; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _onlineLocation; //Field offset: 0x30
	[SerializeField]
	[Space]
	private TextLabel<Int32, Int32> _offlineStatus; //Field offset: 0x38

	public OnlineStatusView() { }

	public void SetOffline(TimeSpan timeSpan) { }

	private void SetOffline(int time, TimeStatus timeStatus) { }

	private void SetOnlineState(bool isOnline) { }

	public void SetOnLocation(LocalizedString currentLocationName) { }

	public void SetOnSettlement(string settlementName, LocalizedString currentLocationName, string suffix) { }

}

