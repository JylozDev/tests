namespace Models.Physics.Serialization.AsyncSerializers;

public class PhysicsLinkedListLinksDataAsyncSerializer : IAsyncSerializer<PhysicsLinkedListLinksData>, ISerializer<PhysicsLinkedListLinksData>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, PhysicsLinkedListLinksData>> <>t__builder; //Field offset: 0x8
		public IBinaryReadStream stream; //Field offset: 0x10
		public PhysicsLinkedListLinksDataAsyncSerializer <>4__this; //Field offset: 0x18
		private IEither<Unit, Int32[]> <getPrevResult>5__2; //Field offset: 0x20
		private IEither<Unit, Int32[]> <getNextResult>5__3; //Field offset: 0x28
		private int <root>5__4; //Field offset: 0x30
		private int <freeNodes>5__5; //Field offset: 0x34
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<Int32[]> _intArraySerializer; //Field offset: 0x10

	public PhysicsLinkedListLinksDataAsyncSerializer() { }

	public PhysicsLinkedListLinksDataAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in ArrayAsyncSerializerSettings pointersAsyncSettings) { }

	public override void Put(PhysicsLinkedListLinksData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PhysicsLinkedListLinksData value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__5))]
	public override IAwaiter<IEither`2<Unit, PhysicsLinkedListLinksData>> TryGetAsync(IBinaryReadStream stream) { }

}

