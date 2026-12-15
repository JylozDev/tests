namespace UnityEngine;

public sealed class ShaderVariantCollection : object
{
	internal struct ShaderVariant
	{
		public Shader shader; //Field offset: 0x0
		public PassType passType; //Field offset: 0x8
		public String[] keywords; //Field offset: 0x10

	}


	public bool isWarmedUp
	{
		[NativeName("IsWarmedUp")]
		 get { } //Length: 118
	}

	public int shaderCount
	{
		 get { } //Length: 118
	}

	public int variantCount
	{
		 get { } //Length: 118
	}

	public int warmedUpVariantCount
	{
		 get { } //Length: 118
	}

	public ShaderVariantCollection() { }

	public bool Add(ShaderVariant variant) { }

	private bool AddVariant(Shader shader, PassType passType, String[] keywords) { }

	private static bool AddVariant_Injected(IntPtr _unity_self, IntPtr shader, PassType passType, String[] keywords) { }

	[NativeName("ClearVariants")]
	public void Clear() { }

	private static void Clear_Injected(IntPtr _unity_self) { }

	public bool Contains(ShaderVariant variant) { }

	private bool ContainsVariant(Shader shader, PassType passType, String[] keywords) { }

	private static bool ContainsVariant_Injected(IntPtr _unity_self, IntPtr shader, PassType passType, String[] keywords) { }

	[NativeName("IsWarmedUp")]
	public bool get_isWarmedUp() { }

	private static bool get_isWarmedUp_Injected(IntPtr _unity_self) { }

	public int get_shaderCount() { }

	private static int get_shaderCount_Injected(IntPtr _unity_self) { }

	public int get_variantCount() { }

	private static int get_variantCount_Injected(IntPtr _unity_self) { }

	public int get_warmedUpVariantCount() { }

	private static int get_warmedUpVariantCount_Injected(IntPtr _unity_self) { }

	[NativeName("CreateFromScript")]
	private static void Internal_Create(ShaderVariantCollection svc) { }

	public bool Remove(ShaderVariant variant) { }

	private bool RemoveVariant(Shader shader, PassType passType, String[] keywords) { }

	private static bool RemoveVariant_Injected(IntPtr _unity_self, IntPtr shader, PassType passType, String[] keywords) { }

	[NativeName("WarmupShaders")]
	public void WarmUp() { }

	private static void WarmUp_Injected(IntPtr _unity_self) { }

	[NativeName("WarmupShadersProgressively")]
	public bool WarmUpProgressively(int variantCount) { }

	private static bool WarmUpProgressively_Injected(IntPtr _unity_self, int variantCount) { }

}

