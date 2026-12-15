namespace Game.Global.Clan.ClanDialog;

public class ClanProtectionLineView : MonoBehaviour
{
	internal enum AppointmentCategory : int
	{
		Sector = 0,
		Business = 1,
	}

	internal enum AppointmentState : int
	{
		BattleInProgress = 0,
		ChangeAppointmentDate = 1,
		BetsPhase = 2,
		AppointmentEstablished = 3,
	}

	private struct BonusView
	{
		public GameObject Container; //Field offset: 0x0
		public LocalizeStringEvent Label; //Field offset: 0x8
		public LocalizeStringEvent Value; //Field offset: 0x10

	}

	[SerializeField]
	private LocalizeStringEvent _categoryName; //Field offset: 0x20
	[SerializeField]
	private LocalizeStringEvent _conquestObjectName; //Field offset: 0x28
	[SerializeField]
	private Image _buildingIcon; //Field offset: 0x30
	[EnumInfo(typeof(AppointmentCategory))]
	[SerializeField]
	[Space]
	private EnumStateElement<AppointmentCategory> _stateProfitCategory; //Field offset: 0x38
	[SerializeField]
	[Space]
	private BonusView _firstBonus; //Field offset: 0x40
	[SerializeField]
	private BonusView _secondBonus; //Field offset: 0x58
	[SerializeField]
	private GameObject _divider; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private TextMeshProUGUI <ProtectionTimeLabel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[EnumInfo(typeof(AppointmentState))]
	[SerializeField]
	private EnumStateElement<AppointmentState> <Appointment>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <ChangeButton>k__BackingField; //Field offset: 0x88

	public private EnumStateElement<AppointmentState> Appointment
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private CompositeButtonView ChangeButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextMeshProUGUI ProtectionTimeLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanProtectionLineView() { }

	public void ClearBonus() { }

	[CompilerGenerated]
	public EnumStateElement<AppointmentState> get_Appointment() { }

	[CompilerGenerated]
	public CompositeButtonView get_ChangeButton() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_ProtectionTimeLabel() { }

	[CompilerGenerated]
	private void set_Appointment(EnumStateElement<AppointmentState> value) { }

	[CompilerGenerated]
	private void set_ChangeButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ProtectionTimeLabel(TextMeshProUGUI value) { }

	public void SetAppointmentCategory(AppointmentCategory category) { }

	public void SetBonus(int bonusIndex, LocalizedString label, LocalizedString bonus) { }

	public void SetCategoryName(LocalizedString category) { }

	public void SetIcon(Sprite icon) { }

	public void SetObjectName(LocalizedString title) { }

}

