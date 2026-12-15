namespace UnityEngine;

[NativeHeader("Modules/SpriteMask/Public/ScriptBindings/SpriteMask.bindings.h")]
[StaticAccessor("SpriteUtilityBindings", StaticAccessorType::DoubleColon (2))]
internal static class SpriteMaskUtility
{

	internal static bool HasSpriteMaskInLayerRange(SortingLayerRange range) { }

	private static bool HasSpriteMaskInLayerRange_Injected(in SortingLayerRange range) { }

}

