namespace Tayx.Graphy;

public class GraphyManager : G_Singleton<GraphyManager>
{
	internal enum LookForAudioListener : int
	{
		ALWAYS = 0,
		ON_SCENE_LOAD = 1,
		NEVER = 2,
	}

	internal enum Mode : int
	{
		FULL = 0,
		LIGHT = 1,
	}

	internal enum ModulePosition : int
	{
		TOP_RIGHT = 0,
		TOP_LEFT = 1,
		BOTTOM_RIGHT = 2,
		BOTTOM_LEFT = 3,
		FREE = 4,
	}

	internal enum ModulePreset : int
	{
		FPS_BASIC = 0,
		FPS_TEXT = 1,
		FPS_FULL = 2,
		FPS_TEXT_RAM_TEXT = 3,
		FPS_FULL_RAM_TEXT = 4,
		FPS_FULL_RAM_FULL = 5,
		FPS_TEXT_RAM_TEXT_AUDIO_TEXT = 6,
		FPS_FULL_RAM_TEXT_AUDIO_TEXT = 7,
		FPS_FULL_RAM_FULL_AUDIO_TEXT = 8,
		FPS_FULL_RAM_FULL_AUDIO_FULL = 9,
		FPS_FULL_RAM_FULL_AUDIO_FULL_ADVANCED_FULL = 10,
		FPS_BASIC_ADVANCED_FULL = 11,
	}

	internal enum ModuleState : int
	{
		FULL = 0,
		TEXT = 1,
		BASIC = 2,
		BACKGROUND = 3,
		OFF = 4,
	}

	internal enum ModuleType : int
	{
		FPS = 0,
		RAM = 1,
		AUDIO = 2,
		ADVANCED = 3,
	}

	[SerializeField]
	private Mode m_graphyMode; //Field offset: 0x20
	[SerializeField]
	private bool m_enableOnStartup; //Field offset: 0x24
	[SerializeField]
	private bool m_keepAlive; //Field offset: 0x25
	[SerializeField]
	private bool m_background; //Field offset: 0x26
	[SerializeField]
	private Color m_backgroundColor; //Field offset: 0x28
	[SerializeField]
	private bool m_enableHotkeys; //Field offset: 0x38
	[SerializeField]
	private Key m_toggleModeKeyCode; //Field offset: 0x3C
	[SerializeField]
	private bool m_toggleModeCtrl; //Field offset: 0x40
	[SerializeField]
	private bool m_toggleModeAlt; //Field offset: 0x41
	[SerializeField]
	private Key m_toggleActiveKeyCode; //Field offset: 0x44
	[SerializeField]
	private bool m_toggleActiveCtrl; //Field offset: 0x48
	[SerializeField]
	private bool m_toggleActiveAlt; //Field offset: 0x49
	[SerializeField]
	private ModulePosition m_graphModulePosition; //Field offset: 0x4C
	[SerializeField]
	private ModuleState m_fpsModuleState; //Field offset: 0x50
	[SerializeField]
	private Color m_goodFpsColor; //Field offset: 0x54
	[SerializeField]
	private int m_goodFpsThreshold; //Field offset: 0x64
	[SerializeField]
	private Color m_cautionFpsColor; //Field offset: 0x68
	[SerializeField]
	private int m_cautionFpsThreshold; //Field offset: 0x78
	[SerializeField]
	private Color m_criticalFpsColor; //Field offset: 0x7C
	[Range(10, 300)]
	[SerializeField]
	private int m_fpsGraphResolution; //Field offset: 0x8C
	[Range(1, 200)]
	[SerializeField]
	private int m_fpsTextUpdateRate; //Field offset: 0x90
	[SerializeField]
	private ModuleState m_ramModuleState; //Field offset: 0x94
	[SerializeField]
	private Color m_allocatedRamColor; //Field offset: 0x98
	[SerializeField]
	private Color m_reservedRamColor; //Field offset: 0xA8
	[SerializeField]
	private Color m_monoRamColor; //Field offset: 0xB8
	[Range(10, 300)]
	[SerializeField]
	private int m_ramGraphResolution; //Field offset: 0xC8
	[Range(1, 200)]
	[SerializeField]
	private int m_ramTextUpdateRate; //Field offset: 0xCC
	[SerializeField]
	private ModuleState m_audioModuleState; //Field offset: 0xD0
	[SerializeField]
	private LookForAudioListener m_findAudioListenerInCameraIfNull; //Field offset: 0xD4
	[SerializeField]
	private AudioListener m_audioListener; //Field offset: 0xD8
	[SerializeField]
	private Color m_audioGraphColor; //Field offset: 0xE0
	[Range(10, 300)]
	[SerializeField]
	private int m_audioGraphResolution; //Field offset: 0xF0
	[Range(1, 200)]
	[SerializeField]
	private int m_audioTextUpdateRate; //Field offset: 0xF4
	[SerializeField]
	private FFTWindow m_FFTWindow; //Field offset: 0xF8
	[SerializeField]
	[Tooltip("Must be a power of 2 and between 64-8192")]
	private int m_spectrumSize; //Field offset: 0xFC
	[SerializeField]
	private ModulePosition m_advancedModulePosition; //Field offset: 0x100
	[SerializeField]
	private ModuleState m_advancedModuleState; //Field offset: 0x104
	private bool m_initialized; //Field offset: 0x108
	private bool m_active; //Field offset: 0x109
	private bool m_focused; //Field offset: 0x10A
	private G_FpsManager m_fpsManager; //Field offset: 0x110
	private G_RamManager m_ramManager; //Field offset: 0x118
	private G_AudioManager m_audioManager; //Field offset: 0x120
	private G_AdvancedData m_advancedData; //Field offset: 0x128
	private G_FpsMonitor m_fpsMonitor; //Field offset: 0x130
	private G_RamMonitor m_ramMonitor; //Field offset: 0x138
	private G_AudioMonitor m_audioMonitor; //Field offset: 0x140
	private ModulePreset m_modulePresetState; //Field offset: 0x148

	public ModulePosition AdvancedModulePosition
	{
		 get { } //Length: 7
		 set { } //Length: 39
	}

	public ModuleState AdvancedModuleState
	{
		 get { } //Length: 7
		 set { } //Length: 157
	}

	public float AllocatedRam
	{
		 get { } //Length: 31
	}

	public Color AllocatedRamColor
	{
		 get { } //Length: 14
		 set { } //Length: 42
	}

	public Color AudioGraphColor
	{
		 get { } //Length: 14
		 set { } //Length: 42
	}

	public int AudioGraphResolution
	{
		 get { } //Length: 7
		 set { } //Length: 38
	}

	public AudioListener AudioListener
	{
		 get { } //Length: 8
		 set { } //Length: 57
	}

	public ModuleState AudioModuleState
	{
		 get { } //Length: 7
		 set { } //Length: 42
	}

	public int AudioTextUpdateRate
	{
		 get { } //Length: 7
		 set { } //Length: 38
	}

	public float AverageFPS
	{
		 get { } //Length: 37
	}

	public bool Background
	{
		 get { } //Length: 5
		 set { } //Length: 98
	}

	public Color BackgroundColor
	{
		 get { } //Length: 11
		 set { } //Length: 102
	}

	public Color CautionFPSColor
	{
		 get { } //Length: 11
		 set { } //Length: 39
	}

	public int CautionFPSThreshold
	{
		 get { } //Length: 4
		 set { } //Length: 35
	}

	public Color CriticalFPSColor
	{
		 get { } //Length: 11
		 set { } //Length: 39
	}

	public float CurrentFPS
	{
		 get { } //Length: 37
	}

	public bool EnableOnStartup
	{
		 get { } //Length: 5
	}

	public FFTWindow FftWindow
	{
		 get { } //Length: 7
		 set { } //Length: 38
	}

	public LookForAudioListener FindAudioListenerInCameraIfNull
	{
		 get { } //Length: 7
		 set { } //Length: 38
	}

	public int FpsGraphResolution
	{
		 get { } //Length: 7
		 set { } //Length: 38
	}

	public ModuleState FpsModuleState
	{
		 get { } //Length: 4
		 set { } //Length: 39
	}

	public int FpsTextUpdateRate
	{
		 get { } //Length: 7
		 set { } //Length: 38
	}

	public Color GoodFPSColor
	{
		 get { } //Length: 11
		 set { } //Length: 39
	}

	public int GoodFPSThreshold
	{
		 get { } //Length: 4
		 set { } //Length: 35
	}

	public ModulePosition GraphModulePosition
	{
		 get { } //Length: 4
		 set { } //Length: 88
	}

	public Mode GraphyMode
	{
		 get { } //Length: 4
		 set { } //Length: 98
	}

	public bool KeepAlive
	{
		 get { } //Length: 5
	}

	public float MaxDB
	{
		 get { } //Length: 31
	}

	public float MaxFPS
	{
		 get { } //Length: 37
	}

	public float MinFPS
	{
		 get { } //Length: 37
	}

	public float MonoRam
	{
		 get { } //Length: 31
	}

	public Color MonoRamColor
	{
		 get { } //Length: 14
		 set { } //Length: 42
	}

	public int RamGraphResolution
	{
		 get { } //Length: 7
		 set { } //Length: 38
	}

	public ModuleState RamModuleState
	{
		 get { } //Length: 7
		 set { } //Length: 42
	}

	public int RamTextUpdateRate
	{
		 get { } //Length: 7
		 set { } //Length: 38
	}

	public float ReservedRam
	{
		 get { } //Length: 31
	}

	public Color ReservedRamColor
	{
		 get { } //Length: 14
		 set { } //Length: 42
	}

	public Single[] Spectrum
	{
		 get { } //Length: 30
	}

	public int SpectrumSize
	{
		 get { } //Length: 7
		 set { } //Length: 38
	}

	protected GraphyManager() { }

	private bool CheckFor1KeyPress(Key key) { }

	private bool CheckFor2KeyPress(Key key1, Key key2) { }

	private bool CheckFor3KeyPress(Key key1, Key key2, Key key3) { }

	private void CheckForHotkeyPresses() { }

	public void Disable() { }

	public void Enable() { }

	public ModulePosition get_AdvancedModulePosition() { }

	public ModuleState get_AdvancedModuleState() { }

	public float get_AllocatedRam() { }

	public Color get_AllocatedRamColor() { }

	public Color get_AudioGraphColor() { }

	public int get_AudioGraphResolution() { }

	public AudioListener get_AudioListener() { }

	public ModuleState get_AudioModuleState() { }

	public int get_AudioTextUpdateRate() { }

	public float get_AverageFPS() { }

	public bool get_Background() { }

	public Color get_BackgroundColor() { }

	public Color get_CautionFPSColor() { }

	public int get_CautionFPSThreshold() { }

	public Color get_CriticalFPSColor() { }

	public float get_CurrentFPS() { }

	public bool get_EnableOnStartup() { }

	public FFTWindow get_FftWindow() { }

	public LookForAudioListener get_FindAudioListenerInCameraIfNull() { }

	public int get_FpsGraphResolution() { }

	public ModuleState get_FpsModuleState() { }

	public int get_FpsTextUpdateRate() { }

	public Color get_GoodFPSColor() { }

	public int get_GoodFPSThreshold() { }

	public ModulePosition get_GraphModulePosition() { }

	public Mode get_GraphyMode() { }

	public bool get_KeepAlive() { }

	public float get_MaxDB() { }

	public float get_MaxFPS() { }

	public float get_MinFPS() { }

	public float get_MonoRam() { }

	public Color get_MonoRamColor() { }

	public int get_RamGraphResolution() { }

	public ModuleState get_RamModuleState() { }

	public int get_RamTextUpdateRate() { }

	public float get_ReservedRam() { }

	public Color get_ReservedRamColor() { }

	public Single[] get_Spectrum() { }

	public int get_SpectrumSize() { }

	private void Init() { }

	private void OnApplicationFocus(bool isFocused) { }

	private void OnDestroy() { }

	private void RefreshAllParameters() { }

	public void set_AdvancedModulePosition(ModulePosition value) { }

	public void set_AdvancedModuleState(ModuleState value) { }

	public void set_AllocatedRamColor(Color value) { }

	public void set_AudioGraphColor(Color value) { }

	public void set_AudioGraphResolution(int value) { }

	public void set_AudioListener(AudioListener value) { }

	public void set_AudioModuleState(ModuleState value) { }

	public void set_AudioTextUpdateRate(int value) { }

	public void set_Background(bool value) { }

	public void set_BackgroundColor(Color value) { }

	public void set_CautionFPSColor(Color value) { }

	public void set_CautionFPSThreshold(int value) { }

	public void set_CriticalFPSColor(Color value) { }

	public void set_FftWindow(FFTWindow value) { }

	public void set_FindAudioListenerInCameraIfNull(LookForAudioListener value) { }

	public void set_FpsGraphResolution(int value) { }

	public void set_FpsModuleState(ModuleState value) { }

	public void set_FpsTextUpdateRate(int value) { }

	public void set_GoodFPSColor(Color value) { }

	public void set_GoodFPSThreshold(int value) { }

	public void set_GraphModulePosition(ModulePosition value) { }

	public void set_GraphyMode(Mode value) { }

	public void set_MonoRamColor(Color value) { }

	public void set_RamGraphResolution(int value) { }

	public void set_RamModuleState(ModuleState value) { }

	public void set_RamTextUpdateRate(int value) { }

	public void set_ReservedRamColor(Color value) { }

	public void set_SpectrumSize(int value) { }

	public void SetModuleMode(ModuleType moduleType, ModuleState moduleState) { }

	public void SetModulePosition(ModuleType moduleType, ModulePosition modulePosition) { }

	public void SetPreset(ModulePreset modulePreset) { }

	private void Start() { }

	public void ToggleActive() { }

	public void ToggleModes() { }

	private void Update() { }

	private void UpdateAllParameters() { }

}

