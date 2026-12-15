namespace DevToDev.Analytics;

public sealed class DTDCustomEventParameters
{
	private readonly Dictionary<String, Object> parameters; //Field offset: 0x10

	public DTDCustomEventParameters() { }

	public void Add(string key, bool value) { }

	public void Add(string key, long value) { }

	public void Add(string key, string value) { }

	public void Add(string key, double value) { }

	private void AddParameter(string key, object value) { }

	internal DTDCustomEventParameters Clone() { }

	public IReadOnlyDictionary<String, Object> GetAllParameters() { }

	private bool KeyIsValid(string key) { }

	public virtual string ToString() { }

}

