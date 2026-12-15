namespace UnityEngine;

[NativeHeader("Runtime/Graphics/Mesh/MeshRenderer.h")]
public class MeshRenderer : Renderer
{

	public Mesh additionalVertexStreams
	{
		 get { } //Length: 144
		 set { } //Length: 186
	}

	public Mesh enlightenVertexStream
	{
		 get { } //Length: 144
		 set { } //Length: 186
	}

	public int subMeshStartIndex
	{
		[NativeName("GetSubMeshStartIndex")]
		 get { } //Length: 118
	}

	public MeshRenderer() { }

	[RequiredByNativeCode]
	private void DontStripMeshRenderer() { }

	public Mesh get_additionalVertexStreams() { }

	private static IntPtr get_additionalVertexStreams_Injected(IntPtr _unity_self) { }

	public Mesh get_enlightenVertexStream() { }

	private static IntPtr get_enlightenVertexStream_Injected(IntPtr _unity_self) { }

	[NativeName("GetSubMeshStartIndex")]
	public int get_subMeshStartIndex() { }

	private static int get_subMeshStartIndex_Injected(IntPtr _unity_self) { }

	public uint GetShaderUserValue() { }

	[FreeFunction(Name = "MeshRendererScripting::GetShaderUserValue", HasExplicitThis = True)]
	internal uint Internal_GetShaderUserValueUInt() { }

	private static uint Internal_GetShaderUserValueUInt_Injected(IntPtr _unity_self) { }

	[FreeFunction(Name = "MeshRendererScripting::SetShaderUserValue", HasExplicitThis = True)]
	internal void Internal_SetShaderUserValueUInt(uint v) { }

	private static void Internal_SetShaderUserValueUInt_Injected(IntPtr _unity_self, uint v) { }

	public void set_additionalVertexStreams(Mesh value) { }

	private static void set_additionalVertexStreams_Injected(IntPtr _unity_self, IntPtr value) { }

	public void set_enlightenVertexStream(Mesh value) { }

	private static void set_enlightenVertexStream_Injected(IntPtr _unity_self, IntPtr value) { }

	public void SetShaderUserValue(uint v) { }

}

