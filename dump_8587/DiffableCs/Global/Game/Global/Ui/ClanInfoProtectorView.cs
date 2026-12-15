namespace Game.Global.UI;

public class ClanInfoProtectorView : MonoBehaviour
{
	[SerializeField]
	private TextLabel<String, String> _protectorLabel; //Field offset: 0x20
	[SerializeField]
	private StateGroup _protectorStateGroup; //Field offset: 0x28
	[SerializeField]
	private Image _emblem; //Field offset: 0x30

	public ClanInfoProtectorView() { }

	public void SetEmblem(Sprite sprite) { }

	public void SetHide() { }

	public void SetLoadingState() { }

	public void SetProtectorName(string defenderTag, string defenderName) { }

}

