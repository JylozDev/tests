namespace Game.Global.UI;

public class ConfiscationNotificationView : MonoBehaviour, INotificationView
{
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <Time>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Animation <Animation>k__BackingField; //Field offset: 0x28

	private Animation Animation
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override bool IsActive
	{
		 get { } //Length: 29
	}

	private TextLabel<Int32> Time
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ConfiscationNotificationView() { }

	[CompilerGenerated]
	private Animation get_Animation() { }

	public override bool get_IsActive() { }

	[CompilerGenerated]
	private TextLabel<Int32> get_Time() { }

	private void OnDisable() { }

	public override void Reset() { }

	[CompilerGenerated]
	private void set_Animation(Animation value) { }

	[CompilerGenerated]
	private void set_Time(TextLabel<Int32> value) { }

	public void SetMessage(long time) { }

	private void Update() { }

}

