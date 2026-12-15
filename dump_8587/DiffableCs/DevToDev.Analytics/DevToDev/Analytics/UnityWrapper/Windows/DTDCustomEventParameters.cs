namespace DevToDev.Analytics.UnityWrapper.Windows;

internal sealed class DTDCustomEventParameters
{
	private readonly Dictionary<String, Object> parameters; //Field offset: 0x10

	public DTDCustomEventParameters() { }

	public void Add(string key, bool value) { }

	public void Add(string key, long value) { }

	public void Add(string key, double value) { }

	public void Add(string key, string value) { }

	internal DTDCustomEventParameters Clone() { }

	public IReadOnlyDictionary<String, Object> GetAllParameters() { }

	internal IReadOnlyDictionary<String, Object> GetParameters() { }

	private void SetAfterValidation(string key, T value) { }

	public virtual string ToString() { }

	private bool ValidateKey(string key) { }

}

