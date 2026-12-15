namespace Game.Global.Clan.ClanDialog.AppointmentsContainer;

public class ClanBetLineView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Money> <Authority>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String, String> <ClanName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizedDateView <Date>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Cancel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private TMP_Text <TeamCapacity>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private LocalizeStringEvent _locationCity; //Field offset: 0x48
	[SerializeField]
	private LocalizeStringEvent _business; //Field offset: 0x50
	[SerializeField]
	private StateElementBase _emptyClan; //Field offset: 0x58
	[SerializeField]
	private Image _businessIcon; //Field offset: 0x60

	public private TextLabel<Money> Authority
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Cancel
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

	public private LocalizedDateView Date
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TMP_Text TeamCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanBetLineView() { }

	[CompilerGenerated]
	public TextLabel<Money> get_Authority() { }

	[CompilerGenerated]
	public CompositeButtonView get_Cancel() { }

	[CompilerGenerated]
	public TextLabel<String, String> get_ClanName() { }

	[CompilerGenerated]
	public LocalizedDateView get_Date() { }

	[CompilerGenerated]
	public TMP_Text get_TeamCapacity() { }

	[CompilerGenerated]
	private void set_Authority(TextLabel<Money> value) { }

	[CompilerGenerated]
	private void set_Cancel(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ClanName(TextLabel<String, String> value) { }

	[CompilerGenerated]
	private void set_Date(LocalizedDateView value) { }

	[CompilerGenerated]
	private void set_TeamCapacity(TMP_Text value) { }

	public void SetCity(LocalizedString title) { }

	public void SetConquestObject(LocalizedString businessName, Sprite businessIcon) { }

	public void SetEmptyClan(bool value) { }

}

