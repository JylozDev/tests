namespace Game.Global.Hardware;

public static class HardwareCheckRules
{
	private const int _microsoftBasicRenderVendorId = 5140; //Field offset: 0x0
	private const string _intelVendor = "GenuineIntel"; //Field offset: 0x0
	private const string _raptorLakeIdentifier = "Family 6 Model 183 "; //Field offset: 0x0
	private static readonly Regex _intelDesktopCore13Or14; //Field offset: 0x0

	private static HardwareCheckRules() { }

	public static bool CanContinue(HardwareIssue issue) { }

	public static HardwareIssue FindIssue(HardwareInfo info, HardwareRequirementsDescription requirements) { }

	private static bool HasOutdatedIntelMicrocode(HardwareInfo info, HardwareRequirementsDescription requirements) { }

}

