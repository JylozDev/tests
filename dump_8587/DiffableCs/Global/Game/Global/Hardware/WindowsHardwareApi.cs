namespace Game.Global.Hardware;

public static class WindowsHardwareApi
{
	private const uint _avx2Feature = 40; //Field offset: 0x0
	private const uint _regStringFlag = 34; //Field offset: 0x0
	private const uint _regBinaryFlag = 8; //Field offset: 0x0
	private const int _successCode = 0; //Field offset: 0x0
	private const string _processorKey = "HARDWARE\DESCRIPTION\System\CentralProcessor\0"; //Field offset: 0x0
	private const string _biosKey = "HARDWARE\DESCRIPTION\System\BIOS"; //Field offset: 0x0
	private static readonly UIntPtr _localMachine; //Field offset: 0x0

	private static WindowsHardwareApi() { }

	public static bool HasAvx2() { }

	private static bool IsProcessorFeaturePresent(uint processorFeature) { }

	private static Byte[] ReadBinary(string subKey, string valueName) { }

	public static string ReadBiosString(string valueName) { }

	public static uint ReadMicrocodeRevision() { }

	public static string ReadProcessorString(string valueName) { }

	private static string ReadString(string subKey, string valueName) { }

	private static Byte[] ReadValue(string subKey, string valueName, uint typeFlag) { }

	private static int RegGetValue(UIntPtr key, string subKey, string valueName, uint flags, IntPtr type, Byte[] data, ref uint dataSize) { }

}

