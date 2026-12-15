namespace Models.Models.Content.Parsers;

public static class LocationStaticGeometryBytes
{
	[CompilerGenerated]
	private struct <TryParseAsync>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, PhysicsData>> <>t__builder; //Field offset: 0x8
		public Byte[] bytes; //Field offset: 0x10
		public Action<Int32, Action> enqueueAsyncAction; //Field offset: 0x18
		public PhysicsDataSerializationAsyncSettings asyncSettings; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x300

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public static readonly TryParse<PhysicsData> TryParseDelegate; //Field offset: 0x0

	private static LocationStaticGeometryBytes() { }

	public static Byte[] ToByteArray(PhysicsData physicsData) { }

	public static bool TryParse(Byte[] bytes, out PhysicsData physicsData) { }

	[AsyncStateMachine(typeof(<TryParseAsync>d__2))]
	public static IAwaiter<IEither`2<Unit, PhysicsData>> TryParseAsync(Action<Int32, Action> enqueueAsyncAction, Byte[] bytes, PhysicsDataSerializationAsyncSettings asyncSettings) { }

}

