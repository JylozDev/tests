namespace DevToDev.Core.Internal.Storages;

internal abstract class DbModel
{
	internal const string ID_KEY = "id"; //Field offset: 0x0
	private readonly Dictionary<String, Object> data; //Field offset: 0x10
	private readonly Dictionary<String, Object> serializableDataCache; //Field offset: 0x18
	private readonly Dictionary<String, JObject> jsonDataCache; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsDirty>k__BackingField; //Field offset: 0x28

	public internal long Id
	{
		 get { } //Length: 185
		internal set { } //Length: 128
	}

	public internal bool IsDirty
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public bool IsStored
	{
		 get { } //Length: 22
	}

	protected DbModel() { }

	internal void ClearData() { }

	public long get_Id() { }

	[CompilerGenerated]
	public bool get_IsDirty() { }

	public bool get_IsStored() { }

	protected bool GetBool(string columnName, bool defaultValue = false) { }

	internal IReadOnlyDictionary<String, Object> GetData() { }

	protected double GetDouble(string columnName, double defaultValue = 0) { }

	protected JObject GetJson(string columnName, JObject defaultValue = null) { }

	protected long GetLong(string columnName, long defaultValue = 0) { }

	protected T GetSerializable(string columnName, T defaultValue = null) { }

	protected string GetString(string columnName, string defaultValue = null) { }

	internal bool HasValue(string columnName) { }

	protected bool IsNull(string columnName) { }

	internal void set_Id(long value) { }

	[CompilerGenerated]
	internal void set_IsDirty(bool value) { }

	protected void SetBool(string columnName, bool value) { }

	internal void SetData(IReadOnlyDictionary<String, Object> loadData) { }

	protected void SetDouble(string columnName, double value) { }

	protected void SetJson(string columnName, JObject json) { }

	protected void SetLong(string columnName, long value) { }

	protected void SetNull(string columnName) { }

	protected void SetSerializable(string columnName, T value) { }

	protected void SetString(string columnName, string value) { }

	private void SetValue(string columnName, object value) { }

	public void Update() { }

}

