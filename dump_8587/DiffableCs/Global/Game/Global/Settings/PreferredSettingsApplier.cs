namespace Game.Global.Settings;

public class PreferredSettingsApplier
{
	private const string _uiBlurKeyword = "_UI_BLUR_ENABLED"; //Field offset: 0x0
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly UniversalRenderPipelineAsset _asset; //Field offset: 0x18
	private readonly ResolutionViewDescription _resolutionViewDescription; //Field offset: 0x20
	private readonly SoundLocalizationViewDescription _soundLocalizationViewDescription; //Field offset: 0x28
	private readonly InputActionAsset _actionAsset; //Field offset: 0x30
	private readonly ShaderWarmupViewDescriptions _shaderWarmupViewDescriptions; //Field offset: 0x38
	private readonly RTPC _masterSound; //Field offset: 0x40
	private readonly RTPC _gameMusicVolume; //Field offset: 0x48
	private readonly RTPC _radioVolume; //Field offset: 0x50
	private readonly RTPC _voicesVolume; //Field offset: 0x58
	private readonly RTPC _effectsVolume; //Field offset: 0x60
	private readonly RTPC _battleVoiceChatVolume; //Field offset: 0x68
	private string _soundOutputDeviceName; //Field offset: 0x70

	public PreferredSettingsApplier(GlobalModel globalModel, GlobalScreenContent globalScreenContent, UniversalRenderPipelineAsset asset, ResolutionViewDescription resolutionViewDescription, SoundLocalizationViewDescription soundLocalizationViewDescription, InputActionAsset actionAsset) { }

	private void ApplyAdditionalLights(bool additionalLights) { }

	public void ApplyGameSettings(GameSetting gameSetting, AdvancedGameSettings advancedGameSettings) { }

	private void ApplySdfDependentEffects(bool grassEffectsEnabled, bool waterEffectsEnabled) { }

	private void ApplyShadowSettings(ShadowsQualityPreset shadowQualityPreset, bool castAdditionalShadows) { }

	public void ApplySound(GameSetting gameSetting) { }

	private void ApplySoundOutputDevice(GameSetting gameSetting, IChangeBufferValue<String> deviceSetting) { }

	private SystemChatPreference GetChatPreference(GameSettingsModel settings) { }

}

