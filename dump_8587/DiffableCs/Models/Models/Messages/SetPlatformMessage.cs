namespace Models.Messages;

public class SetPlatformMessage : Message
{
	private readonly IPrimitiveData<PlatformDescription> _platform; //Field offset: 0x20

	public PlatformDescription Platform
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SetPlatformMessage(PlatformDescription platform) { }

	public SetPlatformMessage() { }

	public PlatformDescription get_Platform() { }

	public virtual string get_Type() { }

}

