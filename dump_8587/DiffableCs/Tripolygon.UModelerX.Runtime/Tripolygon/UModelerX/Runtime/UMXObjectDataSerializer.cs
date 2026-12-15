namespace Tripolygon.UModelerX.Runtime;

public static class UMXObjectDataSerializer
{
	internal struct CommandBackup
	{
		[SerializeField]
		public int CommandIndex; //Field offset: 0x0
		[SerializeField]
		public String[] UndoItems; //Field offset: 0x8
		[SerializeField]
		public String[] RedoItems; //Field offset: 0x10
		[SerializeField]
		public CommandData[] Commands; //Field offset: 0x18

	}

	internal struct CommandData
	{
		[SerializeReference]
		public UMXCommand Command; //Field offset: 0x0
		[SerializeField]
		public EdMeshBackup ShelfBackup; //Field offset: 0x8
		[SerializeField]
		public EdMeshModified ShelfModified; //Field offset: 0x10

	}

	public static float lastBackupTime; //Field offset: 0x0
	public static float updateTime; //Field offset: 0x4

	private static UMXObjectDataSerializer() { }

	public static Byte[] Compress(string text) { }

	private static string EnsureSubfolder(string root, string subfolder) { }

	private static string GenerateUniquePath(string dir, string baseName, string ext) { }

	public static void LoadObject(UModelerXEditableMesh modelerMesh, UMXObjectData objectData) { }

	public static void LoadObjectModifierStackV5(UModelerXEditableMesh modelerMesh, Byte[] dataStream) { }

	public static void LoadObjectModifierStackV5(UModelerXEditableMesh modelerMesh, UMXObjectData objectData) { }

	private static string ResolveWritableRoot(bool preferAssetsInEditor) { }

	private static string SanitizeFileName(string name) { }

	public static void SaveBackupCommandFile(string subfolder) { }

	public static string SaveBackupFile(EdMesh edMesh) { }

	public static void SaveBackupFile(UModelerXEditableMesh modelerMesh, string subfolder) { }

	public static void SaveBackupFile(EdMesh edMesh, string subfolder) { }

	public static string SaveBackupFile(UModelerXEditableMesh modelerMesh) { }

	public static void SaveBackupSystemInfo(string subFolder) { }

	public static string SaveJsonFile(string jsonString, string folder, string baseFileName) { }

	public static bool SaveObjectModifierStack(UModelerXEditableMesh modelerMesh, UMXObjectData objectData = null) { }

	public static Byte[] SaveObjectModifierStackV5(UModelerXEditableMesh modelerMesh) { }

	public static bool SaveObjectModifierStackV5(UModelerXEditableMesh modelerMesh, UMXObjectData objectData) { }

	public static string SaveStringToBinaryFile(string saveData, string folder, string baseFileName) { }

	public static string TryGetAssetsRelativePath(string absolute) { }

}

