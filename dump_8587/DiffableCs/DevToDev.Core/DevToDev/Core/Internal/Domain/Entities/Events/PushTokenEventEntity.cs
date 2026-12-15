namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal sealed class PushTokenEventEntity : IEventEntity
{
	private readonly string code; //Field offset: 0x10
	private readonly long timestamp; //Field offset: 0x18
	private readonly long sessionId; //Field offset: 0x20
	private readonly bool isAllowed; //Field offset: 0x28
	private readonly string token; //Field offset: 0x30
	private readonly string inProgress; //Field offset: 0x38

	public PushTokenEventEntity(long sessionId, bool isAllowed, string token, string inProgress) { }

	public override string GetCode() { }

	public override JObject GetJson() { }

	public virtual string ToString() { }

}

