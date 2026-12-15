namespace Tripolygon.UModelerX.Runtime;

public static class UMXLateProcessor
{
	internal interface ILateEdMeshModified
	{

		public void OnLateEdMeshModified(EdMesh edMesh, UMXCommandModificationType modificationType) { }

	}

	internal struct LateEdMeshBuildSlot
	{
		public readonly UModelerXEditableMesh modelerMesh; //Field offset: 0x0
		public readonly IUMXBuildObject buildObject; //Field offset: 0x8
		public readonly UMXCommandModificationType modificationType; //Field offset: 0x10
		public EdBuildHint buildHint; //Field offset: 0x14
		public Nullable<EdBuildVersion> buildVersion; //Field offset: 0x18

		public LateEdMeshBuildSlot(UModelerXEditableMesh inModeler, IUMXBuildObject inBuildObject, UMXCommandModificationType inModificationType, EdBuildHint inBuildHint) { }

		public LateEdMeshBuildSlot(UModelerXEditableMesh inModeler, IUMXBuildObject inBuildObject, UMXCommandModificationType inModificationType, EdBuildHint inBuildHint, EdBuildVersion edBuildVersion) { }

		public void AddModifier(EdBuildHint buildHint) { }

	}

	internal struct LateEdMeshModifiedSlot
	{
		public readonly EdMesh edMesh; //Field offset: 0x0
		public readonly UMXCommandModificationType modificationType; //Field offset: 0x8
		public readonly ILateEdMeshModified onLateEdMeshModified; //Field offset: 0x10

		public LateEdMeshModifiedSlot(EdMesh inEdMesh, UMXCommandModificationType inModificationType, ILateEdMeshModified inOnLateEdMeshModified) { }

	}

	private static readonly Dictionary<UModelerXEditableMesh, LateEdMeshBuildSlot> lateEdMeshBuildSlots; //Field offset: 0x0
	private static readonly Dictionary<ILateEdMeshModified, LateEdMeshModifiedSlot> lateEdMeshModifiedSlots; //Field offset: 0x8
	private static readonly List<Object> lateDestoryObjectQueue; //Field offset: 0x10

	private static UMXLateProcessor() { }

	public static void EnqueueLateEdMeshBuilding(UModelerXEditableMesh modelerMesh, IUMXBuildObject inBuildObject, UMXCommandModificationType inModificationType, EdBuildHint inBuildHint) { }

	public static void EnqueueLateEdMeshBuilding(UModelerXEditableMesh modelerMesh, IUMXBuildObject inBuildObject, UMXCommandModificationType inModificationType, EdBuildHint inBuildHint, EdBuildVersion edBuildVersion) { }

	public static void EnqueueLateEdMeshModified(EdMesh edMesh, UMXCommandModificationType modificationType, ILateEdMeshModified onEdMeshModified) { }

	public static void EnqueueObjectToDestoryQueue(object obj) { }

	public static void ExecuteAllLateProcesses() { }

	private static void ExecuteLateDestroyObjects() { }

	private static void ExecuteLateEdMeshBuild() { }

	private static void ExecuteLateEdMeshModified() { }

	public static void Update() { }

}

