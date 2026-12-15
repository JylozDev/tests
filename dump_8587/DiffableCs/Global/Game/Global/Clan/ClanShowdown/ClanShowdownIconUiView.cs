namespace Game.Global.Clan.ClanShowdown;

public class ClanShowdownIconUiView : MonoBehaviour
{
	[SerializeField]
	private StateElementBase _timerState; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private DateView <Timer>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private Animation _animation; //Field offset: 0x30

	public private DateView Timer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanShowdownIconUiView() { }

	[CompilerGenerated]
	public DateView get_Timer() { }

	public void PlayBlinkAnim() { }

	[CompilerGenerated]
	private void set_Timer(DateView value) { }

	public void SetALittleTimeLeft(bool value) { }

	public void StopBlinkAnim() { }

}

