namespace Game.Battle.Ui;

public class SurrenderView : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI timer; //Field offset: 0x20
	[SerializeField]
	private StateGroup state; //Field offset: 0x28
	private long _oldSec; //Field offset: 0x30

	public SurrenderView() { }

	public void SetState(SurrenderState newState) { }

	public void SetTime(long time) { }

}

