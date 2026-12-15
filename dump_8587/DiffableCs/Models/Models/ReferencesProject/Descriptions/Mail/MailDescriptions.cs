namespace Models.ReferencesProject.Descriptions.Mail;

public static class MailDescriptions
{
	private static readonly Enum<MailDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly MailDescription <TestCommon>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly MailDescription <TestRealm>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly MailDescription <TestPurchase>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly MailDescription <WelcomeMail>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly MailDescription <RewardMailNone>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static readonly MailDescription <RewardMail>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static readonly MailDescription <RewardMailNoneRealm>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private static readonly MailDescription <RewardMailRealm>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private static readonly MailDescription <ClanWarsMail>k__BackingField; //Field offset: 0x48

	public static MailDescription ClanWarsMail
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<MailDescription> Enum
	{
		 get { } //Length: 78
	}

	public static MailDescription RewardMail
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static MailDescription RewardMailNone
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static MailDescription RewardMailNoneRealm
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static MailDescription RewardMailRealm
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static MailDescription TestCommon
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static MailDescription TestPurchase
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static MailDescription TestRealm
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static MailDescription WelcomeMail
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static MailDescriptions() { }

	private static MailDescription CreateExpired(string id, long expirationTime, bool isPurchase) { }

	private static MailDescription CreateRealm(string id, bool isPurchase) { }

	[CompilerGenerated]
	public static MailDescription get_ClanWarsMail() { }

	public static ReadOnlyEnum<MailDescription> get_Enum() { }

	[CompilerGenerated]
	public static MailDescription get_RewardMail() { }

	[CompilerGenerated]
	public static MailDescription get_RewardMailNone() { }

	[CompilerGenerated]
	public static MailDescription get_RewardMailNoneRealm() { }

	[CompilerGenerated]
	public static MailDescription get_RewardMailRealm() { }

	[CompilerGenerated]
	public static MailDescription get_TestCommon() { }

	[CompilerGenerated]
	public static MailDescription get_TestPurchase() { }

	[CompilerGenerated]
	public static MailDescription get_TestRealm() { }

	[CompilerGenerated]
	public static MailDescription get_WelcomeMail() { }

	private static MailDescription New(string id, bool isRealm, long expirationTime, bool isPurchase) { }

}

