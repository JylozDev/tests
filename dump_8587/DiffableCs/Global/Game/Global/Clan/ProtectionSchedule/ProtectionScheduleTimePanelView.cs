namespace Game.Global.Clan.ProtectionSchedule;

public class ProtectionScheduleTimePanelView : MonoBehaviour
{
	internal enum PhaseState : int
	{
		Upcoming = 0,
		Passed = 1,
	}

	[CompilerGenerated]
	[EnumInfo(typeof(PhaseState))]
	[SerializeField]
	private EnumStateElement<PhaseState> <BetsPhaseState>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<TimeSpan, TimeSpan> <BetsPhaseTimeLabel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[EnumInfo(typeof(PhaseState))]
	[SerializeField]
	private EnumStateElement<PhaseState> <ConflictPhaseState>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<TimeSpan, TimeSpan> <ConflictPhaseTimeLabel>k__BackingField; //Field offset: 0x38

	public private EnumStateElement<PhaseState> BetsPhaseState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<TimeSpan, TimeSpan> BetsPhaseTimeLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<PhaseState> ConflictPhaseState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<TimeSpan, TimeSpan> ConflictPhaseTimeLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ProtectionScheduleTimePanelView() { }

	[CompilerGenerated]
	public EnumStateElement<PhaseState> get_BetsPhaseState() { }

	[CompilerGenerated]
	public TextLabel<TimeSpan, TimeSpan> get_BetsPhaseTimeLabel() { }

	[CompilerGenerated]
	public EnumStateElement<PhaseState> get_ConflictPhaseState() { }

	[CompilerGenerated]
	public TextLabel<TimeSpan, TimeSpan> get_ConflictPhaseTimeLabel() { }

	[CompilerGenerated]
	private void set_BetsPhaseState(EnumStateElement<PhaseState> value) { }

	[CompilerGenerated]
	private void set_BetsPhaseTimeLabel(TextLabel<TimeSpan, TimeSpan> value) { }

	[CompilerGenerated]
	private void set_ConflictPhaseState(EnumStateElement<PhaseState> value) { }

	[CompilerGenerated]
	private void set_ConflictPhaseTimeLabel(TextLabel<TimeSpan, TimeSpan> value) { }

}

