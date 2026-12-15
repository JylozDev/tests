namespace Game.Battle.Ui.CloseRoom;

public class CloseRoomView : MonoBehaviour
{
	[SerializeField]
	private LocalizeStringEvent _message; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private DateView <Timer>k__BackingField; //Field offset: 0x28

	public private DateView Timer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CloseRoomView() { }

	[CompilerGenerated]
	public DateView get_Timer() { }

	[CompilerGenerated]
	private void set_Timer(DateView value) { }

	public void SetMessage(LocalizedString localizedString) { }

}

