namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

internal enum PassMergeState : int
{
	None = -1,
	Begin = 0,
	SubPass = 1,
	End = 2,
}

