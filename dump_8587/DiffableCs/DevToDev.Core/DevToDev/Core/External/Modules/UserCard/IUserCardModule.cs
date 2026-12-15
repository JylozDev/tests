namespace DevToDev.Core.External.Modules.UserCard;

internal interface IUserCardModule
{

	public Task ClearUser() { }

	public Task<Object> Get(string key) { }

	public Task Increment(string key, long value) { }

	public Task Increment(string key, double value) { }

	public Task Set(string key, bool value) { }

	public Task Set(string key, long value) { }

	public Task Set(string key, double value) { }

	public Task Set(string key, string value) { }

	public Task Unset(String[] keys) { }

}

