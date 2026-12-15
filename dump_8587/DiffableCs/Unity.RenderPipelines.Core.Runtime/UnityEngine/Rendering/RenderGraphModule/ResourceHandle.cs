namespace UnityEngine.Rendering.RenderGraphModule;

[IsReadOnly]
internal struct ResourceHandle : IEquatable<ResourceHandle>
{
	private const uint kValidityMask = 4294901760; //Field offset: 0x0
	private const uint kIndexMask = 65535; //Field offset: 0x0
	private static uint s_CurrentValidBit; //Field offset: 0x0
	private static uint s_SharedResourceValidBit; //Field offset: 0x4
	private readonly uint m_Value; //Field offset: 0x0
	private readonly int m_Version; //Field offset: 0x4
	private readonly RenderGraphResourceType m_Type; //Field offset: 0x8

	public int index
	{
		 get { } //Length: 4
	}

	public bool IsVersioned
	{
		 get { } //Length: 9
	}

	public int iType
	{
		 get { } //Length: 67
	}

	public RenderGraphResourceType type
	{
		 get { } //Length: 4
	}

	public int version
	{
		 get { } //Length: 4
	}

	private static ResourceHandle() { }

	internal ResourceHandle(int value, RenderGraphResourceType type, bool shared) { }

	internal ResourceHandle(in ResourceHandle h, int version) { }

	public override bool Equals(ResourceHandle hdl) { }

	public virtual bool Equals(object obj) { }

	public int get_index() { }

	public bool get_IsVersioned() { }

	public int get_iType() { }

	public RenderGraphResourceType get_type() { }

	public int get_version() { }

	public virtual int GetHashCode() { }

	public bool IsNull() { }

	public bool IsValid() { }

	public static void NewFrame(int executionIndex) { }

	public static bool op_Equality(ResourceHandle lhs, ResourceHandle rhs) { }

	public static bool op_Inequality(ResourceHandle lhs, ResourceHandle rhs) { }

}

