namespace Tripolygon.UModelerX.Runtime;

public class UMXObjectData : ScriptableObject
{
	internal enum UMXEdMeshPool : int
	{
		PoolEnd = -1,
		VertexPool = 0,
		EdgePool = 1,
		LoopPool = 2,
		FacePool = 3,
		FaceHolePool = 4,
		UVPool = 5,
		NormalPool = 6,
	}

	internal enum UMXObjectDataType : int
	{
		UMXModifierStackList = 0,
	}

	internal enum UMXObjectDataVersion : int
	{
		Version1 = 1,
		Version2 = 2,
		Version3 = 3,
		Version4 = 4,
		Version5 = 5,
		ModifierStackList_CurrentVersion = 5,
	}

	[HideInInspector]
	[SerializeField]
	public UMXObjectDataType DataType; //Field offset: 0x18
	[HideInInspector]
	[SerializeField]
	public UMXObjectDataVersion DataVersion; //Field offset: 0x1C
	[HideInInspector]
	[SerializeField]
	public List<Material> Materials; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	public Byte[] DataStream; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	public EdBuildVersion RenderableBuildVersion; //Field offset: 0x30

	public bool IsValidData
	{
		 get { } //Length: 30
	}

	public UMXObjectData() { }

	public bool get_IsValidData() { }

}

