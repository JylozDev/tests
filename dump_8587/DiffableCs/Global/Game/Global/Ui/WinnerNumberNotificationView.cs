namespace Game.Global.UI;

public class WinnerNumberNotificationView : MonoBehaviour, INotificationView
{
	[SerializeField]
	private TextMeshProUGUI _text; //Field offset: 0x20
	[SerializeField]
	private Animation _animation; //Field offset: 0x28
	[SerializeField]
	private AnimationClip _redAnimationClip; //Field offset: 0x30
	[SerializeField]
	private AnimationClip _blackAnimationClip; //Field offset: 0x38
	[SerializeField]
	private AnimationClip _greenAnimationClip; //Field offset: 0x40

	public override bool IsActive
	{
		 get { } //Length: 29
	}

	public WinnerNumberNotificationView() { }

	public override bool get_IsActive() { }

	private void OnDisable() { }

	public override void Reset() { }

	public void SetMessage(int winnerNumber) { }

	private void Update() { }

}

