namespace Models.Physics.Serialization.AsyncSerializers;

public class PhysicsShapesDataAsyncSerializer : IAsyncSerializer<PhysicsShapesData>, ISerializer<PhysicsShapesData>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, PhysicsShapesData>> <>t__builder; //Field offset: 0x8
		public PhysicsShapesDataAsyncSerializer <>4__this; //Field offset: 0x10
		public IBinaryReadStream stream; //Field offset: 0x18
		private IEither<Unit, PhysicsShapeLinkedListData`1<PlayerShapeData>> <getPlayersResult>5__2; //Field offset: 0x20
		private IEither<Unit, PhysicsShapeLinkedListData`1<SphereShapeData>> <getSpheresResult>5__3; //Field offset: 0x28
		private IEither<Unit, PhysicsShapeLinkedListData`1<BoxShapeData>> <getBoxesResult>5__4; //Field offset: 0x30
		private IEither<Unit, PhysicsShapeLinkedListData`1<RoundedBoxShapeData>> <getRoundedBoxesResult>5__5; //Field offset: 0x38
		private IEither<Unit, PhysicsLinkedListData`1<TriangleShapeData>> <getTrianglesResult>5__6; //Field offset: 0x40
		private IEither<Unit, PhysicsShapeLinkedListData`1<CapsuleShapeData>> <getCapsulesResult>5__7; //Field offset: 0x48
		private IEither<Unit, PhysicsShapeLinkedListData`1<RuntimeHullShapeData>> <getHullsResult>5__8; //Field offset: 0x50
		private IEither<Unit, PhysicsLinkedListData`1<TerrainShapeData>> <getTerrainsResult>5__9; //Field offset: 0x58
		private IEither<Unit, PhysicsLinkedListData`1<CompoundShapeData>> <getCompoundsResult>5__10; //Field offset: 0x60
		private IEither<Unit, PhysicsLinkedListData`1<HullShapeData>> <getHullDataResult>5__11; //Field offset: 0x68
		private IEither<Unit, PhysicsLinkedListData`1<PhysicsShapeLocalTransformData>> <getLocalTransformsResult>5__12; //Field offset: 0x70
		private IEither<Unit, PhysicsLinkedListData`1<PhysicsShapeCompoundItemData>> <getCompoundItemsResult>5__13; //Field offset: 0x78
		private object <>u__1; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<PhysicsShapeLinkedListData`1<PlayerShapeData>> _playersSerializer; //Field offset: 0x10
	private readonly IAsyncSerializer<PhysicsShapeLinkedListData`1<SphereShapeData>> _spheresSerializer; //Field offset: 0x18
	private readonly IAsyncSerializer<PhysicsShapeLinkedListData`1<BoxShapeData>> _boxesSerializer; //Field offset: 0x20
	private readonly IAsyncSerializer<PhysicsShapeLinkedListData`1<RoundedBoxShapeData>> _roundedBoxesSerializer; //Field offset: 0x28
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<TriangleShapeData>> _trianglesSerializer; //Field offset: 0x30
	private readonly IAsyncSerializer<PhysicsShapeLinkedListData`1<CapsuleShapeData>> _capsulesSerializer; //Field offset: 0x38
	private readonly IAsyncSerializer<PhysicsShapeLinkedListData`1<RuntimeHullShapeData>> _hullsSerializer; //Field offset: 0x40
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<TerrainShapeData>> _terrainsSerializer; //Field offset: 0x48
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<CompoundShapeData>> _compoundsSerializer; //Field offset: 0x50
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<HullShapeData>> _hullDataSerializer; //Field offset: 0x58
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<PhysicsShapeLocalTransformData>> _localTransformsSerializer; //Field offset: 0x60
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<PhysicsShapeCompoundItemData>> _compoundItemsSerializer; //Field offset: 0x68

	public PhysicsShapesDataAsyncSerializer() { }

	public PhysicsShapesDataAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in PhysicsShapesDataAsyncSettings asyncSettings) { }

	public override void Put(PhysicsShapesData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PhysicsShapesData value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__16))]
	public override IAwaiter<IEither`2<Unit, PhysicsShapesData>> TryGetAsync(IBinaryReadStream stream) { }

}

