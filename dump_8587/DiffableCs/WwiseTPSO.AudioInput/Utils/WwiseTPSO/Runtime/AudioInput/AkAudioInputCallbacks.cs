namespace Utils.WwiseTPSO.Runtime.AudioInput;

[BurstCompile]
internal static class AkAudioInputCallbacks
{
	public static class GetFormat_00000009$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(uint playingId, Void* audioFormat) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class GetFormat_00000009$PostfixBurstDelegate : MulticastDelegate
	{

		public GetFormat_00000009$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(uint playingId, Void* audioFormat, AsyncCallback unnamed_param_2, object unnamed_param_3) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(uint playingId, Void* audioFormat) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	private sealed class GetFormatDelegate : MulticastDelegate
	{

		public GetFormatDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(uint playingId, Void* audioFormat, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(uint playingId, Void* audioFormat) { }

	}

	public static class GetSamples_0000000A$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static byte Invoke(uint playingId, Single* samples, uint channelIndex, uint frames) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class GetSamples_0000000A$PostfixBurstDelegate : MulticastDelegate
	{

		public GetSamples_0000000A$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(uint playingId, Single* samples, uint channelIndex, uint frames, AsyncCallback unnamed_param_4, object unnamed_param_5) { }

		public override byte EndInvoke(IAsyncResult unnamed_param_0) { }

		public override byte Invoke(uint playingId, Single* samples, uint channelIndex, uint frames) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	private sealed class GetSamplesDelegate : MulticastDelegate
	{

		public GetSamplesDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(uint playingId, Single* samples, uint channelIndex, uint frames, AsyncCallback callback, object object) { }

		public override byte EndInvoke(IAsyncResult result) { }

		public override byte Invoke(uint playingId, Single* samples, uint channelIndex, uint frames) { }

	}

	private static readonly FunctionPointer<GetFormatDelegate> _getFormat; //Field offset: 0x0
	private static readonly FunctionPointer<GetSamplesDelegate> _getSamples; //Field offset: 0x8

	public static IntPtr GetFormatPointer
	{
		 get { } //Length: 90
	}

	public static IntPtr GetSamplesPointer
	{
		 get { } //Length: 91
	}

	private static AkAudioInputCallbacks() { }

	public static IntPtr get_GetFormatPointer() { }

	public static IntPtr get_GetSamplesPointer() { }

	[BurstCompile(CompileSynchronously = True)]
	[MonoPInvokeCallback(typeof(GetFormatDelegate))]
	private static void GetFormat(uint playingId, Void* audioFormat) { }

	[BurstCompile(CompileSynchronously = True)]
	[MonoPInvokeCallback(typeof(GetFormatDelegate))]
	internal static void GetFormat$BurstManaged(uint playingId, Void* audioFormat) { }

	[BurstCompile(CompileSynchronously = True)]
	[MonoPInvokeCallback(typeof(GetSamplesDelegate))]
	private static byte GetSamples(uint playingId, Single* samples, uint channelIndex, uint frames) { }

	[BurstCompile(CompileSynchronously = True)]
	[MonoPInvokeCallback(typeof(GetSamplesDelegate))]
	internal static byte GetSamples$BurstManaged(uint playingId, Single* samples, uint channelIndex, uint frames) { }

}

