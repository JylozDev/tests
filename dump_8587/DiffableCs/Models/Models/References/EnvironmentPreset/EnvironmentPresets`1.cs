namespace Models.References.EnvironmentPreset;

public class EnvironmentPresets
{
	private readonly Dictionary<String, T> _presetByEnvironment; //Field offset: 0x0
	private readonly T _defaultPreset; //Field offset: 0x0
	private T _currentPreset; //Field offset: 0x0

	public T CurrentPreset
	{
		 get { } //Length: 5
	}

	public EnvironmentPresets`1(Dictionary<String, T> presetByEnvironment, T defaultPreset) { }

	public T get_CurrentPreset() { }

	public void SetPresetByEnvironment(string environment) { }

}

