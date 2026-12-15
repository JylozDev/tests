namespace Models.References.RandomStaticGeometry.Serialization.AsyncSerializers;

public class RandomStaticGeometryGroupItemDescriptionAsyncSerializer : IAsyncSerializer<RandomStaticGeometryGroupItemDescription>, ISerializer<RandomStaticGeometryGroupItemDescription>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, RandomStaticGeometryGroupItemDescription>> <>t__builder; //Field offset: 0x8
		public IBinaryReadStream stream; //Field offset: 0x10
		public RandomStaticGeometryGroupItemDescriptionAsyncSerializer <>4__this; //Field offset: 0x18
		private int <weight>5__2; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<CollidersDescription> _collidersDescriptionSerializer; //Field offset: 0x10

	public RandomStaticGeometryGroupItemDescriptionAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in CollidersDescriptionAsyncSettings collidersDescriptionAsyncSettings) { }

	public override void Put(RandomStaticGeometryGroupItemDescription value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out RandomStaticGeometryGroupItemDescription value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__4))]
	public override IAwaiter<IEither`2<Unit, RandomStaticGeometryGroupItemDescription>> TryGetAsync(IBinaryReadStream stream) { }

}

