namespace Game.Battle.Ui;

public class BollardButtonView : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI timer; //Field offset: 0x20
	[SerializeField]
	private StateGroup _state; //Field offset: 0x28
	[SerializeField]
	private TweenAnimation _showAnimBlink; //Field offset: 0x30
	private long _oldSec; //Field offset: 0x38

	public BollardButtonView() { }

	public void ResetAnimation() { }

	public void SetState(BollardButtonState value) { }

	public void SetTime(long time) { }

}

