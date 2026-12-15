namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal class TrackingStatusEventEntity : IEventEntity
{
	private readonly string code; //Field offset: 0x10
	private readonly long timestamp; //Field offset: 0x18
	private readonly bool trackingAllowed; //Field offset: 0x20
	private readonly string inProgress; //Field offset: 0x28

	public TrackingStatusEventEntity(bool trackingAllowed, string inProgress) { }

	public override string GetCode() { }

	public override JObject GetJson() { }

	public virtual string ToString() { }

}

