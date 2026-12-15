namespace ClientCore.Time.TimeBuffer.Updater;

public class TimeBufferModelUpdater : ITimeBufferModelUpdater
{
	private readonly ITimeBufferModel _model; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly long _recalcPeriod; //Field offset: 0x20

	public TimeBufferModelUpdater(ITimeBufferModel model, INow now, long recalcPeriod) { }

	public override void Update() { }

}

