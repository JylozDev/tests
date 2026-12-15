namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal class CheaterEventEntity : IEventEntity
{
	private readonly string code; //Field offset: 0x10
	private readonly long timestamp; //Field offset: 0x18
	private readonly long sessionId; //Field offset: 0x20
	private readonly long level; //Field offset: 0x28
	private readonly bool cheater; //Field offset: 0x30

	public CheaterEventEntity(long sessionId, long level, bool cheater) { }

	public override string GetCode() { }

	public override JObject GetJson() { }

	public virtual string ToString() { }

}

