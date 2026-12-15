namespace DevToDev.Core.Internal.Services.Implementations;

internal interface IPeopleService : IReleasable
{

	public event Func<Task> OnClearedCard
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Func<Task> OnFilledCustomParams
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Func<Task> OnUserCardChange
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool IsNeedToClear
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnClearedCard(Func<Task> value) { }

	[CompilerGenerated]
	public void add_OnFilledCustomParams(Func<Task> value) { }

	[CompilerGenerated]
	public void add_OnUserCardChange(Func<Task> value) { }

	public void Clear() { }

	public void ClearCustomParams() { }

	public bool Contains(string key) { }

	public bool ContainsUpdates() { }

	public bool get_IsNeedToClear() { }

	public object GetAny(string key) { }

	public long GetCustomParamsCount() { }

	public IReadOnlyDictionary<String, Object> GetEntireParameters() { }

	public String[] GetKeys() { }

	public IReadOnlyDictionary<String, Object> GetUpdatedParameters() { }

	public void ReleaseUpdated() { }

	public bool Remove(string key) { }

	[CompilerGenerated]
	public void remove_OnClearedCard(Func<Task> value) { }

	[CompilerGenerated]
	public void remove_OnFilledCustomParams(Func<Task> value) { }

	[CompilerGenerated]
	public void remove_OnUserCardChange(Func<Task> value) { }

	public void RemoveNulls() { }

	public void SendPeopleCard() { }

	public void set_IsNeedToClear(bool value) { }

	public void SetNull(string key) { }

	public bool SetValue(string key, double value) { }

	public bool SetValue(string key, long value) { }

	public bool SetValue(string key, bool value) { }

	public bool SetValue(string key, string value) { }

	public bool TryGetAny(string key, out object result) { }

	public bool TryGetBool(string key, out bool result) { }

	public bool TryGetDouble(string key, out double result) { }

	public bool TryGetLong(string key, out long result) { }

	public bool TryGetString(string key, out string result) { }

}

