namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal class ProgressionEventEntity : IEventEntity
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, Int64>, String> <>9__14_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, Int64>, String> <>9__14_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__14_0(KeyValuePair<String, Int64> x) { }

		internal string <ToString>b__14_1(KeyValuePair<String, Int64> x) { }

	}

	private readonly string code; //Field offset: 0x10
	private readonly long timestamp; //Field offset: 0x18
	private readonly long sessionId; //Field offset: 0x20
	private readonly long level; //Field offset: 0x28
	private readonly string name; //Field offset: 0x30
	private readonly string source; //Field offset: 0x38
	private readonly Nullable<Int32> difficulty; //Field offset: 0x40
	private readonly bool success; //Field offset: 0x48
	private readonly long duration; //Field offset: 0x50
	private readonly IReadOnlyDictionary<String, Int64> spent; //Field offset: 0x58
	private readonly IReadOnlyDictionary<String, Int64> earned; //Field offset: 0x60

	public ProgressionEventEntity(long sessionId, long level, string name, string source, Nullable<Int32> difficulty, bool success, long duration, IReadOnlyDictionary<String, Int64> spent, IReadOnlyDictionary<String, Int64> earned) { }

	public override string GetCode() { }

	public override JObject GetJson() { }

	public virtual string ToString() { }

}

