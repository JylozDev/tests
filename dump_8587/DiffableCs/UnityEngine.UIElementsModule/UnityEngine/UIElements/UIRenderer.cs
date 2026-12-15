namespace UnityEngine.UIElements;

[NativeType(Header = "Modules/UIElements/Core/Native/Renderer/UIRenderer.h")]
public sealed class UIRenderer : Renderer
{
	internal List<CommandList>[] commandLists; //Field offset: 0x18
	internal bool skipRendering; //Field offset: 0x20

	public UIRenderer() { }

	internal void AddDrawCallData(int safeFrameIndex, int cmdListIndex, Material mat, uint textureSlotCount, uint forceRenderType) { }

	private static void AddDrawCallData_Injected(IntPtr _unity_self, int safeFrameIndex, int cmdListIndex, IntPtr mat, uint textureSlotCount, uint forceRenderType) { }

	[RequiredByNativeCode]
	private static void OnRenderNodeExecute(UIRenderer renderer, int safeFrameIndex, int cmdListIndex) { }

	internal void ResetDrawCallData() { }

	private static void ResetDrawCallData_Injected(IntPtr _unity_self) { }

}

