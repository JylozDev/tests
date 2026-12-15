namespace Models.Data.Mail;

public class MailboxData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, MailData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal MailData <.ctor>b__0_0(int _) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Index>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DictionaryData<Int32, MailData> <Mails>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<Int32> Index
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<Int32, MailData> Mails
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MailboxData() { }

	public void Clear() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Index() { }

	[CompilerGenerated]
	public DictionaryData<Int32, MailData> get_Mails() { }

}

