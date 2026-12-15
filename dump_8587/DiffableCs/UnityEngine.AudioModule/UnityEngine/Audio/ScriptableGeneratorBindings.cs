namespace UnityEngine.Audio;

[NativeHeader("Modules/Audio/Public/ScriptableProcessors/ScriptBindings/ScriptableProcessor.bindings.h")]
internal static class ScriptableGeneratorBindings
{

	[RequiredByNativeCode(GenerateProxy = True)]
	internal static void InstantiateGeneratorFromObject(object generatorObjectDefinition, ref ControlHeader control, out GeneratorInstance runtimeHandle) { }

}

