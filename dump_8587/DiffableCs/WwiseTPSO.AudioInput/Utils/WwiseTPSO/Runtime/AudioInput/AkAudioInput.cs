namespace Utils.WwiseTPSO.Runtime.AudioInput;

public static class AkAudioInput
{
	private const string _soundEngineLibrary = "AkUnitySoundEngine"; //Field offset: 0x0
	private static readonly EventCallback _onEventCallback; //Field offset: 0x0

	private static AkAudioInput() { }

	private static bool Bind(uint playingId, AudioInputBuffer audioBuffer) { }

	private static void OnEventCallback(object cookie, AkCallbackType type, AkCallbackInfo callbackInfo) { }

	public static void PostAudioBuffer(string eventName, GameObject gameObject, AudioInputBuffer audioBuffer) { }

	private static void SetAudioInputCallbacks(IntPtr getAudioSamples, IntPtr getAudioFormat) { }

	private static void Unbind(uint playingId) { }

}

