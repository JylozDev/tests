namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal class DeviceInfoEventEntity : IEventEntity
{
	private readonly string code; //Field offset: 0x10
	private readonly long timestamp; //Field offset: 0x18
	private readonly string osVersion; //Field offset: 0x20
	private readonly string os; //Field offset: 0x28
	private readonly long displayPpi; //Field offset: 0x30
	private readonly string displayResolution; //Field offset: 0x38
	private readonly double displayDiagonal; //Field offset: 0x40
	private readonly string manufacturer; //Field offset: 0x48
	private readonly string model; //Field offset: 0x50
	private readonly int timeZoneOffset; //Field offset: 0x58
	private readonly Nullable<Boolean> isLimitAdTrackingEnabled; //Field offset: 0x5C
	private readonly string advertisingId; //Field offset: 0x60
	private readonly string uuid; //Field offset: 0x68
	private readonly string inProgress; //Field offset: 0x70
	private readonly int deviceType; //Field offset: 0x78

	public DeviceInfoEventEntity(string osVersion, string os, long displayPpi, string displayResolution, double displayDiagonal, string manufacturer, string model, int timeZoneOffset, Nullable<Boolean> isLimitAdTrackingEnabled, string advertisingId, string uuid, string inProgress, int deviceType) { }

	public override string GetCode() { }

	public override JObject GetJson() { }

	public virtual string ToString() { }

}

