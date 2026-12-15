namespace Game.Global.Mail;

public class MailViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<MailDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Title>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Body>k__BackingField; //Field offset: 0x20

	public private LocalizedString Body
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

	public private IdentifiedProperty<MailDescription> Identified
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

	public MailViewDescription() { }

	[CompilerGenerated]
	public LocalizedString get_Body() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<MailDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_Title() { }

	[CompilerGenerated]
	private void set_Body(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<MailDescription> value) { }

	[CompilerGenerated]
	private void set_Title(LocalizedString value) { }

}

