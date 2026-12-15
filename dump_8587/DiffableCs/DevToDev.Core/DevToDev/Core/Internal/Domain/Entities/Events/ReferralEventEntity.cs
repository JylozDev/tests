namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal class ReferralEventEntity : IEventEntity
{
	private readonly string code; //Field offset: 0x10
	private readonly long timestamp; //Field offset: 0x18
	private readonly long sessionId; //Field offset: 0x20
	private readonly string source; //Field offset: 0x28
	private readonly string campaign; //Field offset: 0x30
	private readonly string content; //Field offset: 0x38
	private readonly string medium; //Field offset: 0x40
	private readonly string term; //Field offset: 0x48
	private readonly string inProgress; //Field offset: 0x50

	public ReferralEventEntity(long sessionId, string source, string campaign, string content, string medium, string term, string inProgress) { }

	public override string GetCode() { }

	public override JObject GetJson() { }

	public virtual string ToString() { }

}

