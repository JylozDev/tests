namespace DevToDev.Core.Internal.Managers;

internal interface IABTestsManager
{

	public IDictionary<String, RemoteConfigValue> Config
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int CurrentUserLevel
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDictionary<String, Object> DefaultParams
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<Int64> ExperimentsVersion
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsConfigReseted
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDictionary<String, Object> RemoteParams
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<Int64> RemoteVersion
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public List<Int64> SuitableExperiments
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDictionary<String, ERemoteConfigSource> UpdatedKeys
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDictionary<String, RemoteConfigValue> get_Config() { }

	public int get_CurrentUserLevel() { }

	public IDictionary<String, Object> get_DefaultParams() { }

	public Nullable<Int64> get_ExperimentsVersion() { }

	public bool get_IsConfigReseted() { }

	public IDictionary<String, Object> get_RemoteParams() { }

	public Nullable<Int64> get_RemoteVersion() { }

	public List<Int64> get_SuitableExperiments() { }

	public IDictionary<String, ERemoteConfigSource> get_UpdatedKeys() { }

	public void set_Config(IDictionary<String, RemoteConfigValue> value) { }

	public void set_CurrentUserLevel(int value) { }

	public void set_DefaultParams(IDictionary<String, Object> value) { }

	public void set_ExperimentsVersion(Nullable<Int64> value) { }

	public void set_IsConfigReseted(bool value) { }

	public void set_RemoteParams(IDictionary<String, Object> value) { }

	public void set_RemoteVersion(Nullable<Int64> value) { }

	public void set_SuitableExperiments(List<Int64> value) { }

	public void set_UpdatedKeys(IDictionary<String, ERemoteConfigSource> value) { }

}

