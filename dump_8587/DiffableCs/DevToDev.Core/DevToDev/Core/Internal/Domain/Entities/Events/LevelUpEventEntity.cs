namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal class LevelUpEventEntity : IEventEntity
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, Int64>, String> <>9__12_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, Int64>, String> <>9__12_1; //Field offset: 0x10
		public static Func<KeyValuePair`2<String, Int64>, String> <>9__12_2; //Field offset: 0x18
		public static Func<KeyValuePair`2<String, Int64>, String> <>9__12_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__12_0(KeyValuePair<String, Int64> x) { }

		internal string <ToString>b__12_1(KeyValuePair<String, Int64> x) { }

		internal string <ToString>b__12_2(KeyValuePair<String, Int64> x) { }

		internal string <ToString>b__12_3(KeyValuePair<String, Int64> x) { }

	}

	private readonly string code; //Field offset: 0x10
	private readonly long timestamp; //Field offset: 0x18
	private readonly long level; //Field offset: 0x20
	private readonly long sessionId; //Field offset: 0x28
	private readonly IReadOnlyDictionary<String, Int64> balance; //Field offset: 0x30
	private readonly IReadOnlyDictionary<String, Int64> spent; //Field offset: 0x38
	private readonly IReadOnlyDictionary<String, Int64> earned; //Field offset: 0x40
	private readonly IReadOnlyDictionary<String, Int64> bought; //Field offset: 0x48
	private readonly string inProgress; //Field offset: 0x50

	public LevelUpEventEntity(long level, long sessionId, IReadOnlyDictionary<String, Int64> balance, IReadOnlyDictionary<String, Int64> spent, IReadOnlyDictionary<String, Int64> earned, IReadOnlyDictionary<String, Int64> bought, string inProgress) { }

	public override string GetCode() { }

	public override JObject GetJson() { }

	public virtual string ToString() { }

}

