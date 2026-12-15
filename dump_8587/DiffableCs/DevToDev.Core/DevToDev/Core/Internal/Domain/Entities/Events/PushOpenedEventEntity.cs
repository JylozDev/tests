namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal sealed class PushOpenedEventEntity : IEventEntity
{
	private readonly string code; //Field offset: 0x10
	private readonly long timestamp; //Field offset: 0x18
	private readonly long sessionId; //Field offset: 0x20
	private readonly long pushId; //Field offset: 0x28
	private readonly string buttonId; //Field offset: 0x30
	private readonly string inProgress; //Field offset: 0x38

	public PushOpenedEventEntity(long sessionId, long pushId, string buttonId, string inProgress) { }

	public override string GetCode() { }

	public override JObject GetJson() { }

	public virtual string ToString() { }

}

