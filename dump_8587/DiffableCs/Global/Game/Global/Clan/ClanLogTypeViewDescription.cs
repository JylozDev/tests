namespace Game.Global.Clan;

public class ClanLogTypeViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<ClanLogTypeDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Title>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Localize>k__BackingField; //Field offset: 0x20
	[SerializeField]
	public PaletteColor _color; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private ClanTabs <AvailableOnTabs>k__BackingField; //Field offset: 0x30

	public private ClanTabs AvailableOnTabs
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public Color Color
	{
		 get { } //Length: 51
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<ClanLogTypeDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Localize
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanLogTypeViewDescription() { }

	[CompilerGenerated]
	public ClanTabs get_AvailableOnTabs() { }

	public Color get_Color() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<ClanLogTypeDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_Localize() { }

	[CompilerGenerated]
	public LocalizedString get_Title() { }

	[CompilerGenerated]
	private void set_AvailableOnTabs(ClanTabs value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<ClanLogTypeDescription> value) { }

	[CompilerGenerated]
	private void set_Localize(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Title(LocalizedString value) { }

}

