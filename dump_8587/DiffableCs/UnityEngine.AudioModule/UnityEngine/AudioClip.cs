namespace UnityEngine;

[NativeHeader("Modules/Audio/Public/ScriptBindings/Audio.bindings.h")]
[StaticAccessor("AudioClipBindings", StaticAccessorType::DoubleColon (2))]
public sealed class AudioClip : AudioResource, IAudioGenerator, ICapabilities
{
	internal sealed class PCMReaderCallback : MulticastDelegate
	{

		public PCMReaderCallback(object object, IntPtr method) { }

		public override void Invoke(Single[] data) { }

	}

	internal sealed class PCMSetPositionCallback : MulticastDelegate
	{

		public PCMSetPositionCallback(object object, IntPtr method) { }

		public override void Invoke(int position) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private PCMReaderCallback m_PCMReaderCallback; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private PCMSetPositionCallback m_PCMSetPositionCallback; //Field offset: 0x20

	public int frequency
	{
		 get { } //Length: 118
	}

	[NativeProperty("LengthSec")]
	public float length
	{
		 get { } //Length: 118
	}

	[NativeProperty("SampleCount")]
	public int samples
	{
		 get { } //Length: 118
	}

	private override bool UnityEngine.Audio.GeneratorInstance.ICapabilities.isFinite
	{
		private get { } //Length: 62
	}

	private override bool UnityEngine.Audio.GeneratorInstance.ICapabilities.isRealtime
	{
		private get { } //Length: 62
	}

	private override Nullable<DiscreteTime> UnityEngine.Audio.GeneratorInstance.ICapabilities.length
	{
		private get { } //Length: 62
	}

	private AudioClip() { }

	public int get_frequency() { }

	private static int get_frequency_Injected(IntPtr _unity_self) { }

	public float get_length() { }

	private static float get_length_Injected(IntPtr _unity_self) { }

	public int get_samples() { }

	private static int get_samples_Injected(IntPtr _unity_self) { }

	[RequiredByNativeCode]
	private void InvokePCMReaderCallback_Internal(Single[] data) { }

	[RequiredByNativeCode]
	private void InvokePCMSetPositionCallback_Internal(int position) { }

	private override bool UnityEngine.Audio.GeneratorInstance.ICapabilities.get_isFinite() { }

	private override bool UnityEngine.Audio.GeneratorInstance.ICapabilities.get_isRealtime() { }

	private override Nullable<DiscreteTime> UnityEngine.Audio.GeneratorInstance.ICapabilities.get_length() { }

	private override GeneratorInstance UnityEngine.Audio.IAudioGenerator.CreateInstance(ControlContext context, Nullable<AudioFormat> nestedFormat, CreationParameters parameters) { }

}

