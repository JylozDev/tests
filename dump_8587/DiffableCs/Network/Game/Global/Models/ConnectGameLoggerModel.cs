namespace Game.Global.Models;

public class ConnectGameLoggerModel
{
	private readonly Dictionary<ConnectStep, Int32> _stepsCounter; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"counter", "log", "args"})]
	private readonly Dictionary<ConnectStep, LinkedList`1<ValueTuple`3<Int32, String, Object[]>>> _stepsLogs; //Field offset: 0x18

	public ConnectGameLoggerModel() { }

	private void AddLog(LinkedList<ValueTuple`3<Int32, String, Object[]>> logs, string log, Object[] args) { }

	public void Clear() { }

	public int GetAttempts(ConnectStep step) { }

	public string GetLogString() { }

	public void OnStepFailed(ConnectStep step, string log, Object[] args) { }

	public void OnStepSuccess(ConnectStep step) { }

}

