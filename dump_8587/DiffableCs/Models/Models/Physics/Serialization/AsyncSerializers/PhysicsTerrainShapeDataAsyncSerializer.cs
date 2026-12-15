namespace Models.Physics.Serialization.AsyncSerializers;

public class PhysicsTerrainShapeDataAsyncSerializer : IAsyncSerializer<TerrainShapeData>, ISerializer<TerrainShapeData>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, TerrainShapeData>> <>t__builder; //Field offset: 0x8
		public IBinaryReadStream stream; //Field offset: 0x10
		public PhysicsTerrainShapeDataAsyncSerializer <>4__this; //Field offset: 0x18
		private IEither<Unit, Single[]> <getHeightDataResult>5__2; //Field offset: 0x20
		private IEither<Unit, Single[]> <getSpatialTreeDataResult>5__3; //Field offset: 0x28
		private IEither<Unit, Byte[]> <getSurfaceTypeDataResult>5__4; //Field offset: 0x30
		private IEither<Unit, Single[]> <getEdgeAnglesDataResult>5__5; //Field offset: 0x38
		private IEither<Unit, Byte[]> <getRuntimeSurfaceTypeDataResult>5__6; //Field offset: 0x40
		private float <sizeX>5__7; //Field offset: 0x48
		private float <sizeZ>5__8; //Field offset: 0x4C
		private int <verticesCountX>5__9; //Field offset: 0x50
		private int <verticesCountZ>5__10; //Field offset: 0x54
		private float <thickness>5__11; //Field offset: 0x58
		private float <restitution>5__12; //Field offset: 0x5C
		private float <friction>5__13; //Field offset: 0x60
		private Vector3 <aabbOffsetMin>5__14; //Field offset: 0x64
		private Vector3 <aabbOffsetMax>5__15; //Field offset: 0x70
		private object <>u__1; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<Single[]> _floatArraySerializer; //Field offset: 0x10
	private readonly IAsyncSerializer<Byte[]> _byteArraySerializer; //Field offset: 0x18
	private readonly ISerializer<Vector3> _vector3Serializer; //Field offset: 0x20

	public PhysicsTerrainShapeDataAsyncSerializer() { }

	public PhysicsTerrainShapeDataAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in PhysicsTerrainShapeDataAsyncSettings asyncSettings) { }

	public override void Put(TerrainShapeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out TerrainShapeData value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__7))]
	public override IAwaiter<IEither`2<Unit, TerrainShapeData>> TryGetAsync(IBinaryReadStream stream) { }

}

