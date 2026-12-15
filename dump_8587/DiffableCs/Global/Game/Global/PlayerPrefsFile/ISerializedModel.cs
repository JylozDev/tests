namespace Game.Global.PlayerPrefsFile;

public interface ISerializedModel
{

	public string DebugName
	{
		 get { } //Length: 0
	}

	public bool IsDirty
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsInitialized
	{
		 get { } //Length: 0
	}

	public bool Deserialize(IValue value) { }

	public string get_DebugName() { }

	public bool get_IsDirty() { }

	public bool get_IsInitialized() { }

	public IValue Serialize() { }

	public void set_IsDirty(bool value) { }

	public void SetInitialized() { }

}

