namespace Models.References.RandomStaticGeometry.Serialization.AsyncSerializers;

public class RandomStaticGeometryGroupDescriptionAsyncSerializer : IAsyncSerializer<RandomStaticGeometryGroupDescription>, ISerializer<RandomStaticGeometryGroupDescription>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, RandomStaticGeometryGroupDescription>> <>t__builder; //Field offset: 0x8
		public RandomStaticGeometryGroupDescriptionAsyncSerializer <>4__this; //Field offset: 0x10
		public IBinaryReadStream stream; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<RandomStaticGeometryGroupItemDescription[]> _itemsSerializer; //Field offset: 0x10

	public RandomStaticGeometryGroupDescriptionAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in AsyncItemsArrayAsyncSerializerSettings itemsAsyncSettings, in CollidersDescriptionAsyncSettings collidersDescriptionAsyncSettings) { }

	public override void Put(RandomStaticGeometryGroupDescription value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out RandomStaticGeometryGroupDescription value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__4))]
	public override IAwaiter<IEither`2<Unit, RandomStaticGeometryGroupDescription>> TryGetAsync(IBinaryReadStream stream) { }

}

