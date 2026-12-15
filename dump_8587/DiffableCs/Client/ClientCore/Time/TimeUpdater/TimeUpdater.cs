namespace ClientCore.Time.TimeUpdater;

public class TimeUpdater : ITimeUpdater
{
	private readonly INow _now; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private readonly ClientServerShiftModel _shiftModel; //Field offset: 0x20
	private readonly ITimeBufferModelUpdater _inputTimeBufferModelUpdater; //Field offset: 0x28
	private readonly ITimeBufferModelUpdater _updateTimeBufferModelUpdater; //Field offset: 0x30
	private long _clientTs; //Field offset: 0x38

	public TimeUpdater(INow now, TimeModel time) { }

	private int CalculateUpdateBufferTime(long clientNow, long simulationNow, long clientReceiveTs, long updateTickIndex) { }

	private long ClampCalculatedValue(long oldValue, long calculatedValue, float valueChangeSpeed, long dt) { }

	private void FillInputsBuffer() { }

	private void FillUpdatesBuffer(long clientNow) { }

	private void FillUpdatesShifts(long rtt) { }

	private long GetNextServerTickTs(long serverTs) { }

	private void InitTime(long clientTs, long rawRtt) { }

	public override void Update(long rawRtt) { }

	private void UpdateTime(long previousClientTs, long currentClientTs, long rawRtt) { }

}

