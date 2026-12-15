namespace Tripolygon.UModelerX.Runtime;

public class EdMeshPartialBackupPool : IExtraPoolBackup, ISerializationCallbackReceiver
{
	public Dictionary<Int32, Int32> BackupDataIndices; //Field offset: 0x0
	[SerializeField]
	public T[] BackupDatas; //Field offset: 0x0
	[SerializeField]
	public EdElemHeader[] BackupHeaders; //Field offset: 0x0
	[SerializeField]
	public EdElemPool BackupPool; //Field offset: 0x0

	public EdMeshPartialBackupPool`1() { }

	public EdMeshPartialBackupPool`1(EdElemPool backupPool) { }

	public int Add(EdElemHeader header, T backupData) { }

	public void Backup(EdMesh edMesh, EdExtraPool extraPool, int id) { }

	public override void Clear() { }

	public T Get(int elementID) { }

	public T GetRef(int elementID) { }

	public int GetValueID(int elementID) { }

	public void SetCapacity(int capacity) { }

	private override EdElemPool Tripolygon.UModelerX.Runtime.IExtraPoolBackup.GetPool() { }

	private override void Tripolygon.UModelerX.Runtime.IExtraPoolBackup.SetPool(EdElemPool backupPool) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	public void UpdateIDHash() { }

}

