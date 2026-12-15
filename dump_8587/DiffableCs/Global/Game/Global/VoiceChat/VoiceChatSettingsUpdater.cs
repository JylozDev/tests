namespace Game.Global.VoiceChat;

public class VoiceChatSettingsUpdater : IUpdater
{
	private const string _disableEchoCancellation = "DisableEchoCancelation"; //Field offset: 0x0
	private const string _disableNoiseSuppression = "DisableNoiseSupression"; //Field offset: 0x0
	private const string _disableAutoGain = "DisableAutoGainControl"; //Field offset: 0x0
	private readonly GameSetting _gameSettings; //Field offset: 0x10
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x18
	private readonly RTCInterface _rtcInterface; //Field offset: 0x20
	private readonly RTCAudioInterface _audioInterface; //Field offset: 0x28
	private readonly VoiceChatGlobalModel _voiceChatGlobalModel; //Field offset: 0x30
	private readonly OnSetInputDeviceSettingsCallback _onSetInputDeviceSettings; //Field offset: 0x38
	private Nullable<VoiceChatMode> _voiceChatMode; //Field offset: 0x40
	private Nullable<Boolean> _isEchoCancellationDisabled; //Field offset: 0x48
	private Nullable<Boolean> _isNoiseSuppressionDisabled; //Field offset: 0x4A
	private Nullable<Boolean> _isAutoGainDisabled; //Field offset: 0x4C
	private string _audioInputDeviceName; //Field offset: 0x50
	private bool _isRequesting; //Field offset: 0x58

	public VoiceChatSettingsUpdater(GameSetting gameSettings, EosGlobalModel eosGlobalModel, VoiceChatGlobalModel voiceChatGlobalModel) { }

	private void OnSetInputDeviceSettings(ref OnSetInputDeviceSettingsCallbackInfo data) { }

	public override void Update() { }

	private void UpdateAudioInputSettings() { }

	private bool UpdateRtcSetting(string setting, ref Nullable<Boolean>& currentValue, bool value) { }

	private void UpdateRtcSettings(out bool needReconnect) { }

	private void UpdateVoiceChatMode(out bool needReconnect) { }

}

