namespace DevToDev.Core.External.Modules.Manage;

internal interface IManageModule
{

	public string ExcludeMigrationVersion
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string SdkVersion
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string get_ExcludeMigrationVersion() { }

	public string get_SdkVersion() { }

	public Task<String[]> GetFallbackProxyUrls() { }

	public Task<String> GetTestCustomUrl() { }

	public Task<String> GetTestProxyUrl() { }

	public void set_ExcludeMigrationVersion(string value) { }

	public void set_SdkVersion(string value) { }

	public void SetFallbackProxyUrls(String[] urls) { }

	public void SetTestCustomUrl(string url) { }

	public void SetTestProxyUrl(string url) { }

	public void TestLogs() { }

	public void TestString(string value) { }

}

