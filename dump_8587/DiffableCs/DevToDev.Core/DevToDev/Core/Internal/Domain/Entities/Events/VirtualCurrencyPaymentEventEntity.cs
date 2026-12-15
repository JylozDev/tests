namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal class VirtualCurrencyPaymentEventEntity : IEventEntity
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, Int32>, String> <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__12_0(KeyValuePair<String, Int32> x) { }

	}

	private readonly string code; //Field offset: 0x10
	private readonly long timestamp; //Field offset: 0x18
	private readonly long level; //Field offset: 0x20
	private readonly long sessionId; //Field offset: 0x28
	private readonly int purchaseAmount; //Field offset: 0x30
	private readonly string purchaseId; //Field offset: 0x38
	private readonly string purchaseType; //Field offset: 0x40
	private readonly IReadOnlyDictionary<String, Int32> purchasePrice; //Field offset: 0x48
	private readonly string inProgress; //Field offset: 0x50

	public VirtualCurrencyPaymentEventEntity(long level, long sessionId, int purchaseAmount, string purchaseId, string purchaseType, IReadOnlyDictionary<String, Int32> purchasePrice, string inProgress) { }

	public override string GetCode() { }

	public override JObject GetJson() { }

	public virtual string ToString() { }

}

