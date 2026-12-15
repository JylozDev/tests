namespace UnityEngine.Rendering;

[IsReadOnly]
[NativeHeader("Runtime/Shaders/Keywords/KeywordSpaceScriptBindings.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[UsedByNativeCode]
public struct GlobalKeyword
{
	internal readonly uint m_Index; //Field offset: 0x0

	public string name
	{
		 get { } //Length: 9
	}

	public GlobalKeyword(string name) { }

	public static GlobalKeyword Create(string name) { }

	[FreeFunction("ShaderScripting::CreateGlobalKeyword")]
	private static void CreateGlobalKeyword(string keyword) { }

	private static void CreateGlobalKeyword_Injected(ref ManagedSpanWrapper keyword) { }

	public string get_name() { }

	[FreeFunction("ShaderScripting::GetGlobalKeywordCount")]
	private static uint GetGlobalKeywordCount() { }

	[FreeFunction("ShaderScripting::GetGlobalKeywordIndex")]
	private static uint GetGlobalKeywordIndex(string keyword) { }

	private static uint GetGlobalKeywordIndex_Injected(ref ManagedSpanWrapper keyword) { }

	[FreeFunction("ShaderScripting::GetGlobalKeywordName")]
	private static string GetGlobalKeywordName(uint keywordIndex) { }

	private static void GetGlobalKeywordName_Injected(uint keywordIndex, out ManagedSpanWrapper ret) { }

	public virtual string ToString() { }

}

