namespace Game.Global.ScheduleTooltip;

public class RealmScheduleTooltipView : MonoBehaviour
{
	internal enum RealmScheduleState : int
	{
		Empty = 0,
		HasSchedule = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private RealmScheduleDayRowView[] <DayRows>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[EnumInfo(typeof(RealmScheduleState))]
	[SerializeField]
	private EnumStateElement<RealmScheduleState> <ScheduleState>k__BackingField; //Field offset: 0x28

	public private RealmScheduleDayRowView[] DayRows
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<RealmScheduleState> ScheduleState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmScheduleTooltipView() { }

	[CompilerGenerated]
	public RealmScheduleDayRowView[] get_DayRows() { }

	[CompilerGenerated]
	public EnumStateElement<RealmScheduleState> get_ScheduleState() { }

	[CompilerGenerated]
	private void set_DayRows(RealmScheduleDayRowView[] value) { }

	[CompilerGenerated]
	private void set_ScheduleState(EnumStateElement<RealmScheduleState> value) { }

}

