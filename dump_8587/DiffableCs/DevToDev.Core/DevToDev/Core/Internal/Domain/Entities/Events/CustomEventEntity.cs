namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal class CustomEventEntity : IEventEntity
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, Object>, String> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__10_0(KeyValuePair<String, Object> x) { }

	}

	private readonly string code; //Field offset: 0x10
	private readonly long timestamp; //Field offset: 0x18
	private readonly long level; //Field offset: 0x20
	private readonly long sessionId; //Field offset: 0x28
	private readonly string name; //Field offset: 0x30
	private readonly IReadOnlyDictionary<String, Object> parameters; //Field offset: 0x38
	private readonly string inProgress; //Field offset: 0x40

	public CustomEventEntity(long level, long sessionId, string name, IReadOnlyDictionary<String, Object> parameters, string inProgress) { }

	public override string GetCode() { }

	public override JObject GetJson() { }

	public virtual string ToString() { }

}

