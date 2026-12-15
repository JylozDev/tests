namespace Models.Messages.Mail;

public class RemoveMailsMessage : Message
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IPrimitiveData`1<Int32>> <>9__2_0; //Field offset: 0x8
		public static Func<IPrimitiveData`1<Int32>, Int32> <>9__4_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<Int32> <.ctor>b__2_0() { }

		internal int <get_MailIds>b__4_0(IPrimitiveData<Int32> mailId) { }

	}

	private readonly ListData<IPrimitiveData`1<Int32>> _mailIds; //Field offset: 0x20

	public List<Int32> MailIds
	{
		 get { } //Length: 300
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public RemoveMailsMessage(List<Int32> mailIds) { }

	public RemoveMailsMessage() { }

	public List<Int32> get_MailIds() { }

	public virtual string get_Type() { }

}

