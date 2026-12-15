namespace Models.References.RandomStaticGeometry.Serialization.AsyncSerializers;

public class LocationRandomStaticGeometryDescriptionAsyncSerializer : IAsyncSerializer<LocationRandomStaticGeometryDescription>, ISerializer<LocationRandomStaticGeometryDescription>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, LocationRandomStaticGeometryDescription>> <>t__builder; //Field offset: 0x8
		public LocationRandomStaticGeometryDescriptionAsyncSerializer <>4__this; //Field offset: 0x10
		public IBinaryReadStream stream; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<RandomStaticGeometryGroupDescription[]> _groupsSerializer; //Field offset: 0x10

	public LocationRandomStaticGeometryDescriptionAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in RandomStaticGeometrySerializationAsyncSettings asyncSettings) { }

	public override void Put(LocationRandomStaticGeometryDescription value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out LocationRandomStaticGeometryDescription value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__4))]
	public override IAwaiter<IEither`2<Unit, LocationRandomStaticGeometryDescription>> TryGetAsync(IBinaryReadStream stream) { }

}

