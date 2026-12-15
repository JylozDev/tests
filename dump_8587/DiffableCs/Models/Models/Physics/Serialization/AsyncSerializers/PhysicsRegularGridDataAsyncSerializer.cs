namespace Models.Physics.Serialization.AsyncSerializers;

public class PhysicsRegularGridDataAsyncSerializer : IAsyncSerializer<PhysicsRegularGridData>, ISerializer<PhysicsRegularGridData>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, PhysicsRegularGridData>> <>t__builder; //Field offset: 0x8
		public IBinaryReadStream stream; //Field offset: 0x10
		public PhysicsRegularGridDataAsyncSerializer <>4__this; //Field offset: 0x18
		private IEither<Unit, PhysicsRegularGridNodeData[]> <getNodesResult>5__2; //Field offset: 0x20
		private IEither<Unit, PhysicsLinkedListData`1<PhysicsRegularGridItemData>> <getItemsResult>5__3; //Field offset: 0x28
		private IEither<Unit, PhysicsLinkedListData`1<PhysicsRegularGridLinkData>> <getLinksResult>5__4; //Field offset: 0x30
		private int <nodesCountX>5__5; //Field offset: 0x38
		private int <nodesCountY>5__6; //Field offset: 0x3C
		private int <nodesCountZ>5__7; //Field offset: 0x40
		private float <startX>5__8; //Field offset: 0x44
		private float <startY>5__9; //Field offset: 0x48
		private float <startZ>5__10; //Field offset: 0x4C
		private float <nodeSize>5__11; //Field offset: 0x50
		private object <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<PhysicsRegularGridNodeData[]> _nodesSerializer; //Field offset: 0x10
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<PhysicsRegularGridItemData>> _itemsSerializer; //Field offset: 0x18
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<PhysicsRegularGridLinkData>> _linksSerializer; //Field offset: 0x20

	public PhysicsRegularGridDataAsyncSerializer() { }

	public PhysicsRegularGridDataAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in PhysicsRegularGridDataAsyncSettings asyncSettings) { }

	public override void Put(PhysicsRegularGridData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PhysicsRegularGridData value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__7))]
	public override IAwaiter<IEither`2<Unit, PhysicsRegularGridData>> TryGetAsync(IBinaryReadStream stream) { }

}

