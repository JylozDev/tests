namespace UnityEngine.Audio;

[NativeHeader("Modules/Audio/Public/ScriptableProcessors/ScriptBindings/ScriptableProcessor.bindings.h")]
[RequiredByNativeCode]
public struct ControlContext
{
	private ControlHeader* m_Header; //Field offset: 0x0
	internal Handle m_Handle; //Field offset: 0x8

	internal ControlContext(Void* headerThatShouldBeOfResourceType) { }

	[RequiredByNativeCode(GenerateProxy = True)]
	internal static void CleanupHeader(ref ControlHeader header) { }

	public bool Exists(ProcessorInstance processorInstance) { }

	public Configuration GetConfiguration(GeneratorInstance generatorInstance) { }

}

