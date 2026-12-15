namespace Game.Global.ModalDialog.Countdown;

public class ModalCountdownView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private DateView <DateView>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private StateElementBase _countdownState; //Field offset: 0x28
	[SerializeField]
	private GameObject _countdownGameObject; //Field offset: 0x30

	public private DateView DateView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ModalCountdownView() { }

	[CompilerGenerated]
	public DateView get_DateView() { }

	[CompilerGenerated]
	private void set_DateView(DateView value) { }

	public void SetActive(bool isActive) { }

	public void SetState(ModalCountdownState state) { }

}

