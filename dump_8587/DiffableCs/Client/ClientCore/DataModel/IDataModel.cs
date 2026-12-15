namespace ClientCore.DataModel;

public interface IDataModel
{

	public IData Data
	{
		 get { } //Length: 0
	}

	public IDataBackups DataBackups
	{
		 get { } //Length: 0
	}

	public IDataTickModel DataTickModel
	{
		 get { } //Length: 0
	}

	public bool IsPredictable
	{
		 get { } //Length: 0
	}

	public bool IsSimulated
	{
		 get { } //Length: 0
	}

	public void Clear() { }

	public void From(IBinaryReadStream stream, long tickIndex) { }

	public IData get_Data() { }

	public IDataBackups get_DataBackups() { }

	public IDataTickModel get_DataTickModel() { }

	public bool get_IsPredictable() { }

	public bool get_IsSimulated() { }

	public void Revert(long tickIndex) { }

	public void SetPredictable(bool value) { }

	public void Update(IBinaryReadStream stream, bool hasUpdate, long fromTickIndex, long toTickIndex, bool forceRevert = false) { }

	public void UpdateBackups(long newBackupTickIndex, long oldBackupTickIndex) { }

}

