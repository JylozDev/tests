//Type is in global namespace

public static class AkAudioInputManager
{
	internal sealed class AudioFormatDelegate : MulticastDelegate
	{

		public AudioFormatDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(uint playingID, AkAudioFormat format, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(uint playingID, AkAudioFormat format) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::StdCall (3))]
	internal sealed class AudioFormatInteropDelegate : MulticastDelegate
	{

		public AudioFormatInteropDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(uint playingID, IntPtr format, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(uint playingID, IntPtr format) { }

	}

	internal sealed class AudioSamplesDelegate : MulticastDelegate
	{

		public AudioSamplesDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(uint playingID, uint channelIndex, Single[] samples, AsyncCallback callback, object object) { }

		public override bool EndInvoke(IAsyncResult result) { }

		public override bool Invoke(uint playingID, uint channelIndex, Single[] samples) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::StdCall (3))]
	internal sealed class AudioSamplesInteropDelegate : MulticastDelegate
	{

		public AudioSamplesInteropDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(uint playingID, out Single[] samples, uint channelIndex, uint frames, AsyncCallback callback, object object) { }

		public override bool EndInvoke(IAsyncResult result) { }

		public override bool Invoke(uint playingID, out Single[] samples, uint channelIndex, uint frames) { }

	}

	private static bool initialized; //Field offset: 0x0
	private static readonly Dictionary<UInt32, AudioSamplesDelegate> audioSamplesDelegates; //Field offset: 0x8
	private static readonly Dictionary<UInt32, AudioFormatDelegate> audioFormatDelegates; //Field offset: 0x10
	private static readonly AkAudioFormat audioFormat; //Field offset: 0x18
	private static readonly AudioSamplesInteropDelegate audioSamplesDelegate; //Field offset: 0x20
	private static readonly AudioFormatInteropDelegate audioFormatDelegate; //Field offset: 0x28

	private static AkAudioInputManager() { }

	private static void AddPlayingID(uint playingID, AudioSamplesDelegate sampleDelegate, AudioFormatDelegate formatDelegate) { }

	private static void EventCallback(object cookie, AkCallbackType type, AkCallbackInfo callbackInfo) { }

	[MonoPInvokeCallback(typeof(AudioFormatInteropDelegate))]
	private static void InternalAudioFormatDelegate(uint playingID, IntPtr format) { }

	[MonoPInvokeCallback(typeof(AudioSamplesInteropDelegate))]
	private static bool InternalAudioSamplesDelegate(uint playingID, Single[] samples, uint channelIndex, uint frames) { }

	public static uint PostAudioInputEvent(uint akEventID, GameObject gameObject, AudioSamplesDelegate sampleDelegate, AudioFormatDelegate formatDelegate = null) { }

	public static uint PostAudioInputEvent(string akEventName, GameObject gameObject, AudioSamplesDelegate sampleDelegate, AudioFormatDelegate formatDelegate = null) { }

	private static void TryInitialize() { }

}

