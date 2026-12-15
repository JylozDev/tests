namespace Game.Global;

public class LocationNameViewDescription : IIdentified
{
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private Text <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ShortName>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Description>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Subtitle>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[Header("Global Map")]
	[SerializeField]
	private Sprite <RealmLocationIcon>k__BackingField; //Field offset: 0x38

	public private LocalizedString Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 5
	}

	public private Text Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Sprite RealmLocationIcon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString ShortName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Subtitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LocationNameViewDescription() { }

	[CompilerGenerated]
	public LocalizedString get_Description() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public Text get_Name() { }

	[CompilerGenerated]
	public Sprite get_RealmLocationIcon() { }

	[CompilerGenerated]
	public LocalizedString get_ShortName() { }

	[CompilerGenerated]
	public LocalizedString get_Subtitle() { }

	[CompilerGenerated]
	private void set_Description(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Name(Text value) { }

	[CompilerGenerated]
	private void set_RealmLocationIcon(Sprite value) { }

	[CompilerGenerated]
	private void set_ShortName(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Subtitle(LocalizedString value) { }

}

