namespace Game.Global.BattlePass;

public class BattlePassSeasonHeaderView : MonoBehaviour
{
	internal enum TimerState : int
	{
		Normal = 0,
		ExpiringSoon = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private TextLabel<TimeSpan> <Timer>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<TimerState> <TimerStateValue>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<LocalizedString> <Title>k__BackingField; //Field offset: 0x30

	public private TextLabel<TimeSpan> Timer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<TimerState> TimerStateValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<LocalizedString> Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BattlePassSeasonHeaderView() { }

	[CompilerGenerated]
	public TextLabel<TimeSpan> get_Timer() { }

	[CompilerGenerated]
	public EnumStateElement<TimerState> get_TimerStateValue() { }

	[CompilerGenerated]
	public TextLabel<LocalizedString> get_Title() { }

	[CompilerGenerated]
	private void set_Timer(TextLabel<TimeSpan> value) { }

	[CompilerGenerated]
	private void set_TimerStateValue(EnumStateElement<TimerState> value) { }

	[CompilerGenerated]
	private void set_Title(TextLabel<LocalizedString> value) { }

}

