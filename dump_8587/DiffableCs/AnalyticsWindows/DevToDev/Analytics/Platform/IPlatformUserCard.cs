namespace DevToDev.Analytics.Platform;

internal interface IPlatformUserCard
{

	public void ClearUser() { }

	public void Get(string key, Action<Object> onGet) { }

	public void Increment(string key, long value) { }

	public void Increment(string key, double value) { }

	public void Set(string key, bool value) { }

	public void Set(string key, long value) { }

	public void Set(string key, double value) { }

	public void Set(string key, string value) { }

	public void SetCheater(bool value) { }

	public void SetTester(bool value) { }

	public void Unset(String[] keys) { }

}

