namespace UnityEngine.Audio;

[NativeHeader("Modules/Audio/Public/ScriptableProcessors/ScriptableProcessor.h")]
[RequiredByNativeCode]
internal struct ProcessorHeader
{
	private Void* m_Control; //Field offset: 0x0
	internal Handle DualThreadHandle; //Field offset: 0x8
	internal IntPtr NativeProcessorFunction; //Field offset: 0x18
	internal IntPtr NativeControlFunction; //Field offset: 0x20
	internal IntPtr ProcessorReflectionData; //Field offset: 0x28
	internal IntPtr ControlReflectionData; //Field offset: 0x30

}

