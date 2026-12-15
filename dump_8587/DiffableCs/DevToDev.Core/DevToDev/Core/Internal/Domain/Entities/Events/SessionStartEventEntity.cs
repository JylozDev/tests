namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal class SessionStartEventEntity : IEventEntity
{
	private readonly string code; //Field offset: 0x10
	private readonly long timestamp; //Field offset: 0x18
	private readonly long sessionId; //Field offset: 0x20
	private readonly long level; //Field offset: 0x28
	private readonly string inProgress; //Field offset: 0x30

	public SessionStartEventEntity(long sessionId, long level, string inProgress) { }

	public override string GetCode() { }

	public override JObject GetJson() { }

	public virtual string ToString() { }

}

