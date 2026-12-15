namespace Models.Messages;

public class ChangeCodexEntryMessage : Message
{
	private readonly IPrimitiveData<CodexDescription> _page; //Field offset: 0x20
	private readonly IPrimitiveData<Boolean> _isStarted; //Field offset: 0x28
	private readonly IPrimitiveData<Boolean> _isFinished; //Field offset: 0x30

	public bool IsFinished
	{
		 get { } //Length: 70
	}

	public bool IsStarted
	{
		 get { } //Length: 70
	}

	public CodexDescription Page
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ChangeCodexEntryMessage(CodexDescription page, bool isStarted, bool isFinished) { }

	public ChangeCodexEntryMessage() { }

	public bool get_IsFinished() { }

	public bool get_IsStarted() { }

	public CodexDescription get_Page() { }

	public virtual string get_Type() { }

}

