namespace DevToDev.Core.Internal.Services.Implementations;

internal interface IEventService : IReleasable
{

	public event Action OnFullStack
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public long Count
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnFullStack(Action value) { }

	public void AddEvent(IEventEntity eventEntity) { }

	public void AddEventForUser(IEventEntity eventEntity, long userId) { }

	public void AddEventOrReplace(IEventEntity eventEntity) { }

	public void Clear() { }

	public long get_Count() { }

	[CompilerGenerated]
	public void remove_OnFullStack(Action value) { }

}

