namespace Game.Device;

public class InputDeviceResolver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<InputDevice, Boolean> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <CheckCorrectDevices>b__5_0(InputDevice item) { }

	}

	private readonly DeviceModel _deviceModel; //Field offset: 0x10
	private readonly InputActions _inputActions; //Field offset: 0x18
	private readonly InputUser _inputUser; //Field offset: 0x20

	public InputDeviceResolver(DeviceModel deviceModel, InputActions inputActions) { }

	private bool CheckCorrectDevices(DeviceId deviceId, out InputDevice[] devices) { }

	public void Clear() { }

	private InputDevice[] GetNeedDevices(DeviceId deviceId) { }

	public bool HasDevice() { }

	private void OnDeviceChange(InputDevice inputDevice, InputDeviceChange inputDeviceChange) { }

	private void SetDevices(DeviceId deviceId, InputDevice[] devices) { }

}

