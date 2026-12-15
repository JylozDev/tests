namespace Game.Global.Clan.ClanDialog.AppointmentsContainer;

public class ClanShowdownLineView : MonoBehaviour
{
	internal enum Actions : int
	{
		Attack = 0,
		Protect = 1,
	}

	internal enum VisibleState : int
	{
		Timer = 0,
		Button = 1,
		Battle = 2,
	}

	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String, String> <ClanName>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedDateView <Date>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int64> <WaitForAppointmentTimer>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Enter>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int64> <BattlePreparationPhaseTimer>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private TMP_Text <CompetitorsCapacity>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private StateElementBase _visibleState; //Field offset: 0x50
	[SerializeField]
	private StateElementBase _actionState; //Field offset: 0x58
	[SerializeField]
	private LocalizeStringEvent _locationCity; //Field offset: 0x60
	[SerializeField]
	private LocalizeStringEvent _business; //Field offset: 0x68
	[SerializeField]
	private GameObject _loading; //Field offset: 0x70

	public private TextLabel<Int64> BattlePreparationPhaseTimer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<String, String> ClanName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TMP_Text CompetitorsCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedDateView Date
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Enter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int64> WaitForAppointmentTimer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanShowdownLineView() { }

	[CompilerGenerated]
	public TextLabel<Int64> get_BattlePreparationPhaseTimer() { }

	[CompilerGenerated]
	public TextLabel<String, String> get_ClanName() { }

	[CompilerGenerated]
	public TMP_Text get_CompetitorsCapacity() { }

	[CompilerGenerated]
	public LocalizedDateView get_Date() { }

	[CompilerGenerated]
	public CompositeButtonView get_Enter() { }

	[CompilerGenerated]
	public TextLabel<Int64> get_WaitForAppointmentTimer() { }

	[CompilerGenerated]
	private void set_BattlePreparationPhaseTimer(TextLabel<Int64> value) { }

	[CompilerGenerated]
	private void set_ClanName(TextLabel<String, String> value) { }

	[CompilerGenerated]
	private void set_CompetitorsCapacity(TMP_Text value) { }

	[CompilerGenerated]
	private void set_Date(LocalizedDateView value) { }

	[CompilerGenerated]
	private void set_Enter(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_WaitForAppointmentTimer(TextLabel<Int64> value) { }

	public void SetAction(Actions value) { }

	public void SetCity(LocalizedString title) { }

	public void SetConquestObject(LocalizedString name) { }

	public void SetLoading(bool isBattleEnter) { }

	public void SetVisibleState(VisibleState value) { }

}

