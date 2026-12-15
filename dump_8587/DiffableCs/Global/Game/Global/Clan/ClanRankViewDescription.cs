namespace Game.Global.Clan;

public class ClanRankViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<ClanRankDescription> <Identified>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <IconName>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Icon>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private string <Pictogram>k__BackingField; //Field offset: 0x38

	public private LocalizedString Icon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString IconName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<ClanRankDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string Pictogram
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanRankViewDescription() { }

	[CompilerGenerated]
	public LocalizedString get_Icon() { }

	[CompilerGenerated]
	public LocalizedString get_IconName() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<ClanRankDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public string get_Pictogram() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Icon(LocalizedString value) { }

	[CompilerGenerated]
	private void set_IconName(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<ClanRankDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Pictogram(string value) { }

}

