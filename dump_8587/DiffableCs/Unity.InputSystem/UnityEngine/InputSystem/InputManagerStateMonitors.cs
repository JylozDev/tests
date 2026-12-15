namespace UnityEngine.InputSystem;

internal sealed class InputManagerStateMonitors
{
	public struct StateChangeMonitorListener
	{
		public InputControl control; //Field offset: 0x0
		public IInputStateChangeMonitor monitor; //Field offset: 0x8
		public long monitorIndex; //Field offset: 0x10
		public uint groupIndex; //Field offset: 0x18

	}

	public struct StateChangeMonitorsForDevice
	{
		public BitRegion[] memoryRegions; //Field offset: 0x0
		public StateChangeMonitorListener[] listeners; //Field offset: 0x8
		public DynamicBitfield signalled; //Field offset: 0x10
		public bool needToUpdateOrderingOfMonitors; //Field offset: 0x30
		public bool needToCompactArrays; //Field offset: 0x31

		public int count
		{
			 get { } //Length: 4
		}

		public void Add(InputControl control, IInputStateChangeMonitor monitor, long monitorIndex, uint groupIndex) { }

		public void Clear() { }

		public void CompactArrays() { }

		public int get_count() { }

		public void Remove(IInputStateChangeMonitor monitor, long monitorIndex, bool deferRemoval) { }

		private void RemoveAt(int i) { }

		public void SortMonitorsByIndex() { }

	}

	private struct StateChangeMonitorTimeout
	{
		public InputControl control; //Field offset: 0x0
		public double time; //Field offset: 0x8
		public IInputStateChangeMonitor monitor; //Field offset: 0x10
		public long monitorIndex; //Field offset: 0x18
		public int timerIndex; //Field offset: 0x20

	}

	private readonly Func<Int32> m_GetDeviceCount; //Field offset: 0x10
	private readonly Func<Boolean> m_IsProcessingEvents; //Field offset: 0x18
	private readonly IInputRuntime m_Runtime; //Field offset: 0x20
	internal StateChangeMonitorsForDevice[] m_MonitorsPerDevice; //Field offset: 0x28
	private InlinedArray<StateChangeMonitorTimeout> m_Timeouts; //Field offset: 0x30

	internal IInputRuntime CapturedRuntime
	{
		internal get { } //Length: 5
	}

	public InputManagerStateMonitors(Func<Int32> getDeviceCount, Func<Boolean> isProcessingEvents, IInputRuntime runtime) { }

	public void AddStateChangeMonitor(InputControl control, IInputStateChangeMonitor monitor, long monitorIndex, uint groupIndex) { }

	public void AddStateChangeMonitorTimeout(InputControl control, IInputStateChangeMonitor monitor, double time, long monitorIndex, int timerIndex) { }

	private void ClearMonitorsAndTimeoutsForDevice(InputDevice device) { }

	public void FireStateChangeNotifications() { }

	internal void FireStateChangeNotifications(int deviceIndex, double internalTime, InputEvent* eventPtr) { }

	internal IInputRuntime get_CapturedRuntime() { }

	internal void OnDeviceRemoved(InputDevice device) { }

	internal bool ProcessStateChange(int deviceIndex, Void* newStateFromEvent, Void* oldStateOfDevice, uint newStateSizeInBytes, uint newStateOffsetInBytes) { }

	internal void ProcessTimeouts() { }

	public void RemoveStateChangeMonitor(InputControl control, IInputStateChangeMonitor monitor, long monitorIndex) { }

	public void RemoveStateChangeMonitorTimeout(IInputStateChangeMonitor monitor, long monitorIndex, int timerIndex) { }

	public void SignalStateChangeMonitor(InputControl control, IInputStateChangeMonitor monitor) { }

	internal void SortMonitorsForDeviceIfNeeded(int deviceIndex) { }

}

