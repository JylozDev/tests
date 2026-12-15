namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal class RealCurrencyPaymentEventEntity : IEventEntity
{
	private readonly string code; //Field offset: 0x10
	private readonly long timestamp; //Field offset: 0x18
	private readonly long sessionId; //Field offset: 0x20
	private readonly long level; //Field offset: 0x28
	private readonly double price; //Field offset: 0x30
	private readonly string orderId; //Field offset: 0x38
	private readonly string productId; //Field offset: 0x40
	private readonly string currencyCode; //Field offset: 0x48
	private readonly string inProgress; //Field offset: 0x50

	public RealCurrencyPaymentEventEntity(long level, long sessionId, double price, string orderId, string productId, string currencyCode, string inProgress) { }

	public override string GetCode() { }

	public override JObject GetJson() { }

	public virtual string ToString() { }

}

