namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal class AdImpressionEventEntity : IEventEntity
{
	private readonly string code; //Field offset: 0x10
	private readonly long timestamp; //Field offset: 0x18
	private readonly long sessionId; //Field offset: 0x20
	private readonly string network; //Field offset: 0x28
	private readonly double revenue; //Field offset: 0x30
	private readonly string source; //Field offset: 0x38
	private readonly string placement; //Field offset: 0x40
	private readonly string unit; //Field offset: 0x48
	private readonly string inProgress; //Field offset: 0x50

	public AdImpressionEventEntity(long sessionId, string network, double revenue, string placement, string unit, string inProgress) { }

	public override string GetCode() { }

	public override JObject GetJson() { }

	public virtual string ToString() { }

}

