namespace Game.Global.Settings.VoiceChat;

[CreateAssetMenu(fileName = "VoiceChatSettingsPreset", menuName = "ScriptableObjects/Settings/VoiceChatSettingsPreset")]
public class VoiceChatSettingsPreset : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private VoiceChatMode <Mode>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private float <OutputVolume>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private float <InputVolume>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private string <InputDevice>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private bool <EchoCancellation>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private bool <NoiseSuppression>k__BackingField; //Field offset: 0x31
	[CompilerGenerated]
	[SerializeField]
	private bool <AutoGain>k__BackingField; //Field offset: 0x32

	public private bool AutoGain
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool EchoCancellation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private string InputDevice
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float InputVolume
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private VoiceChatMode Mode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool NoiseSuppression
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float OutputVolume
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public VoiceChatSettingsPreset() { }

	[CompilerGenerated]
	public bool get_AutoGain() { }

	[CompilerGenerated]
	public bool get_EchoCancellation() { }

	[CompilerGenerated]
	public string get_InputDevice() { }

	[CompilerGenerated]
	public float get_InputVolume() { }

	[CompilerGenerated]
	public VoiceChatMode get_Mode() { }

	[CompilerGenerated]
	public bool get_NoiseSuppression() { }

	[CompilerGenerated]
	public float get_OutputVolume() { }

	[CompilerGenerated]
	private void set_AutoGain(bool value) { }

	[CompilerGenerated]
	private void set_EchoCancellation(bool value) { }

	[CompilerGenerated]
	private void set_InputDevice(string value) { }

	[CompilerGenerated]
	private void set_InputVolume(float value) { }

	[CompilerGenerated]
	private void set_Mode(VoiceChatMode value) { }

	[CompilerGenerated]
	private void set_NoiseSuppression(bool value) { }

	[CompilerGenerated]
	private void set_OutputVolume(float value) { }

}

