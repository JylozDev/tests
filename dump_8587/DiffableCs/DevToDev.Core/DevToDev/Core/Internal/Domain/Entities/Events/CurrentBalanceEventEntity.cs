namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal class CurrentBalanceEventEntity : IEventEntity
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, Int64>, String> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__8_0(KeyValuePair<String, Int64> x) { }

	}

	private readonly string code; //Field offset: 0x10
	private readonly long timestamp; //Field offset: 0x18
	private readonly long sessionId; //Field offset: 0x20
	private readonly long level; //Field offset: 0x28
	private readonly IReadOnlyDictionary<String, Int64> balance; //Field offset: 0x30

	public CurrentBalanceEventEntity(long sessionId, long level, IReadOnlyDictionary<String, Int64> balance) { }

	public override string GetCode() { }

	public override JObject GetJson() { }

	public virtual string ToString() { }

}

