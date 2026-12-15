namespace Models.Models.Content.Parsers;

public static class LocationRandomStaticGeometryBytes
{
	[CompilerGenerated]
	private struct <TryParseAsync>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, LocationRandomStaticGeometryDescription>> <>t__builder; //Field offset: 0x8
		public Byte[] bytes; //Field offset: 0x10
		public Action<Int32, Action> enqueueAsyncAction; //Field offset: 0x18
		public RandomStaticGeometrySerializationAsyncSettings asyncSettings; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public static readonly TryParse<LocationRandomStaticGeometryDescription> TryParseDelegate; //Field offset: 0x0

	private static LocationRandomStaticGeometryBytes() { }

	public static Byte[] ToByteArray(LocationRandomStaticGeometryDescription randomStaticGeometryDescription) { }

	public static bool TryParse(Byte[] bytes, out LocationRandomStaticGeometryDescription randomStaticGeometryDescription) { }

	[AsyncStateMachine(typeof(<TryParseAsync>d__2))]
	public static IAwaiter<IEither`2<Unit, LocationRandomStaticGeometryDescription>> TryParseAsync(Action<Int32, Action> enqueueAsyncAction, Byte[] bytes, RandomStaticGeometrySerializationAsyncSettings asyncSettings) { }

}

