namespace Tripolygon.UModelerX.Runtime;

public class UMXObjectManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<UModelerXObjectManageData> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <ClearUnloadScenesObject>b__3_0(UModelerXObjectManageData a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public Scene scene; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal bool <GetScenesObject>b__0(UModelerXObjectManageData a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public Scene scene; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal bool <ClearScenesObject>b__0(UModelerXObjectManageData a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public UModelerXEditableMesh editableMesh; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal bool <GetUModelerXObjectManageData>b__0(UModelerXObjectManageData a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public SourceMesh sourceMesh; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal bool <GetUModelerXObjectManageData>b__0(UModelerXObjectManageData a) { }

	}

	public class UModelerXObjectManageData
	{
		[SerializeField]
		internal UModelerXEditableMesh editableMesh; //Field offset: 0x10
		[SerializeField]
		internal Scene scene; //Field offset: 0x18
		[SerializeField]
		internal bool removeObject; //Field offset: 0x1C
		[SerializeField]
		internal List<Object> assetDataList; //Field offset: 0x20

		public UModelerXObjectManageData(UModelerXEditableMesh editableMesh) { }

	}

	private static UMXObjectManager mananger; //Field offset: 0x0
	[SerializeField]
	private List<UModelerXObjectManageData> umodelerXObjectsManageData; //Field offset: 0x20

	public UMXObjectManager() { }

	internal void AddManageData(UModelerXObjectManageData manageData) { }

	internal void ClearScenesObject(Scene scene) { }

	internal void ClearUnloadScenesObject() { }

	public static UMXObjectManager GetObjectMananger() { }

	internal List<UModelerXObjectManageData> GetScenesObject(Scene scene) { }

	internal UModelerXObjectManageData GetUModelerXObjectManageData(UModelerXEditableMesh editableMesh) { }

	internal UModelerXObjectManageData GetUModelerXObjectManageData(SourceMesh sourceMesh) { }

}

