namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal class CurrencyAccrualEventEntity : IEventEntity
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, Int64>, String> <>9__9_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, Int64>, String> <>9__9_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__9_0(KeyValuePair<String, Int64> x) { }

		internal string <ToString>b__9_1(KeyValuePair<String, Int64> x) { }

	}

	private readonly string code; //Field offset: 0x10
	private readonly long timestamp; //Field offset: 0x18
	private readonly long level; //Field offset: 0x20
	private readonly long sessionId; //Field offset: 0x28
	private readonly IReadOnlyDictionary<String, IReadOnlyDictionary`2<String, Int64>> bought; //Field offset: 0x30
	private readonly IReadOnlyDictionary<String, IReadOnlyDictionary`2<String, Int64>> earned; //Field offset: 0x38

	public CurrencyAccrualEventEntity(long timestamp, long level, long sessionId, IReadOnlyDictionary<String, IReadOnlyDictionary`2<String, Int64>> bought, IReadOnlyDictionary<String, IReadOnlyDictionary`2<String, Int64>> earned) { }

	public override string GetCode() { }

	public override JObject GetJson() { }

	public virtual string ToString() { }

}

