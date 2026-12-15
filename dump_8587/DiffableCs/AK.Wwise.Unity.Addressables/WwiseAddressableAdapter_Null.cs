//Type is in global namespace

public class WwiseAddressableAdapter_Null
{
	private bool _shouldLogMissmatch; //Field offset: 0x10
	private string _currentIntegrationVersion; //Field offset: 0x18
	private string _packageVersion; //Field offset: 0x20

	public WwiseAddressableAdapter_Null() { }

	public override void CreateFolderFromAkUtilities(string folderPath) { }

	public override string GetFullPath(string basePath, string relativePath) { }

	private static string GetPackageVersion() { }

	public override string GetRootOuputPath() { }

	public override bool IsAutoBankEnabled() { }

	public void LogMissMatchVersion() { }

	private void LogNotImplemented(string methodName = null) { }

	public override string MakeRelativePath(string fromPath, string toPath) { }

	public override void ResetInstance(ref AkUnitySoundEngineInitialization instance) { }

	public override void WwiseError(string message) { }

	public override void WwiseErrorFormat(string message, Object[] args) { }

	public override void WwiseLog(string message) { }

	public override void WwiseLogFormat(string message, Object[] args) { }

	public override void WwiseWarning(string message) { }

	public override void WwiseWarningFormat(string message, Object[] args) { }

}

