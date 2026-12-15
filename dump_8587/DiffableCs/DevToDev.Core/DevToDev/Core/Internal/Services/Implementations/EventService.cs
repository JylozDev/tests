namespace DevToDev.Core.Internal.Services.Implementations;

internal class EventService : IEventService, IReleasable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal bool <get_Count>b__0(EventEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public string eventCode; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		internal bool <AddEventOrReplace>b__0(EventEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public long userId; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal bool <AddEventForUser>b__0(UserEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		internal bool <Clear>b__0(EventEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public UserEntry activeUser; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		internal bool <CheckForFullStack>b__0(EventEntry x) { }

	}

	private IStateManager stateManager; //Field offset: 0x10
	private IEventsController eventController; //Field offset: 0x18
	private IRepository<UserEntry> userRepository; //Field offset: 0x20
	private IRepository<EventEntry> eventRepository; //Field offset: 0x28
	[CompilerGenerated]
	private Action OnFullStack; //Field offset: 0x30

	public override event Action OnFullStack
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override long Count
	{
		 get { } //Length: 285
	}

	public EventService(IStateManager stateManager, IEventsController eventController, IRepository<UserEntry> userRepository, IRepository<EventEntry> eventRepository) { }

	[CompilerGenerated]
	public override void add_OnFullStack(Action value) { }

	public override void AddEvent(IEventEntity eventEntity) { }

	public override void AddEventForUser(IEventEntity eventEntity, long userId) { }

	private void AddEventForUser(IEventEntity eventEntity, UserEntry userEntry) { }

	public override void AddEventOrReplace(IEventEntity eventEntity) { }

	private void CheckForFullStack() { }

	public override void Clear() { }

	public override long get_Count() { }

	public override void Release() { }

	[CompilerGenerated]
	public override void remove_OnFullStack(Action value) { }

	private bool ValidateExcludeAll() { }

}

