namespace Game.Global.UI;

public class WinnersNotificationView : MonoBehaviour, INotificationView
{
	[SerializeField]
	private TextMeshProUGUI _text; //Field offset: 0x20
	[SerializeField]
	private Animation _animation; //Field offset: 0x28

	public override bool IsActive
	{
		 get { } //Length: 29
	}

	public WinnersNotificationView() { }

	public override bool get_IsActive() { }

	private void OnDisable() { }

	public override void Reset() { }

	public void SetMessage(string winnersList) { }

	private void Update() { }

}

