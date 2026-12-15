namespace Models.Physics.Serialization.AsyncSerializers;

public class PhysicsConstraintsDataAsyncSerializer : IAsyncSerializer<PhysicsConstraintsData>, ISerializer<PhysicsConstraintsData>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, PhysicsConstraintsData>> <>t__builder; //Field offset: 0x8
		public PhysicsConstraintsDataAsyncSerializer <>4__this; //Field offset: 0x10
		public IBinaryReadStream stream; //Field offset: 0x18
		private IEither<Unit, PhysicsLinkedListData`1<DistanceNormalConstraintData>> <getDistanceNormalConstraintsResult>5__2; //Field offset: 0x20
		private IEither<Unit, PhysicsLinkedListData`1<LinearVelocityLimitationConstraintData>> <getLinearVelocityLimitationConstraintsResult>5__3; //Field offset: 0x28
		private IEither<Unit, PhysicsLinkedListData`1<StaticContactConstraintData>> <getStaticContactConstraintsResult>5__4; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<PhysicsLinkedListData`1<DistanceNormalConstraintData>> _distanceNormalConstraintsSerializer; //Field offset: 0x10
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<LinearVelocityLimitationConstraintData>> _linearVelocityLimitationConstraintDataSerializer; //Field offset: 0x18
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<StaticContactConstraintData>> _staticContactConstraintsSerializer; //Field offset: 0x20

	public PhysicsConstraintsDataAsyncSerializer() { }

	public PhysicsConstraintsDataAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in PhysicsConstraintsDataAsyncSettings asyncSettings) { }

	public override void Put(PhysicsConstraintsData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PhysicsConstraintsData value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__7))]
	public override IAwaiter<IEither`2<Unit, PhysicsConstraintsData>> TryGetAsync(IBinaryReadStream stream) { }

}

