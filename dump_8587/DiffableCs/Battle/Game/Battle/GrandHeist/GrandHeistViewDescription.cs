namespace Game.Battle.GrandHeist;

public class GrandHeistViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<GrandHeistDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private Text <GlobalNotification>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Text <ChatMessage>k__BackingField; //Field offset: 0x20

	public private Text ChatMessage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text GlobalNotification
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

	public private IdentifiedProperty<GrandHeistDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GrandHeistViewDescription() { }

	[CompilerGenerated]
	public Text get_ChatMessage() { }

	[CompilerGenerated]
	public Text get_GlobalNotification() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<GrandHeistDescription> get_Identified() { }

	[CompilerGenerated]
	private void set_ChatMessage(Text value) { }

	[CompilerGenerated]
	private void set_GlobalNotification(Text value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<GrandHeistDescription> value) { }

}

