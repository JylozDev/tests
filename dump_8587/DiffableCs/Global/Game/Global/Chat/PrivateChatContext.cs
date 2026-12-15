namespace Game.Global.Chat;

public class PrivateChatContext
{
	[CompilerGenerated]
	private readonly PublicIdModel <PublicIdModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IRoomConnection <Room>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<IChatMessageSource> <Sources>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ExpiringResourceModel <Cooldown>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly INow <Now>k__BackingField; //Field offset: 0x30

	public ExpiringResourceModel Cooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public INow Now
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public PublicIdModel PublicIdModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IRoomConnection Room
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public List<IChatMessageSource> Sources
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public PrivateChatContext() { }

	[CompilerGenerated]
	public ExpiringResourceModel get_Cooldown() { }

	[CompilerGenerated]
	public INow get_Now() { }

	[CompilerGenerated]
	public PublicIdModel get_PublicIdModel() { }

	[CompilerGenerated]
	public IRoomConnection get_Room() { }

	[CompilerGenerated]
	public List<IChatMessageSource> get_Sources() { }

	[CompilerGenerated]
	public void set_Cooldown(ExpiringResourceModel value) { }

	[CompilerGenerated]
	public void set_Now(INow value) { }

	[CompilerGenerated]
	public void set_PublicIdModel(PublicIdModel value) { }

	[CompilerGenerated]
	public void set_Room(IRoomConnection value) { }

	[CompilerGenerated]
	public void set_Sources(List<IChatMessageSource> value) { }

}

