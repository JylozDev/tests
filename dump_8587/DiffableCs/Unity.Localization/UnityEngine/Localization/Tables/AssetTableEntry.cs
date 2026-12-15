namespace UnityEngine.Localization.Tables;

public class AssetTableEntry : TableEntry
{
	[CompilerGenerated]
	private AsyncOperationHandle<Object[]> <PreloadAsyncOperation>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private AsyncOperationHandle <AsyncOperation>k__BackingField; //Field offset: 0x40
	private string m_GuidCache; //Field offset: 0x58
	private string m_SubAssetNameCache; //Field offset: 0x60

	public string Address
	{
		 get { } //Length: 27
		 set { } //Length: 79
	}

	internal AsyncOperationHandle AsyncOperation
	{
		[CompilerGenerated]
		internal get { } //Length: 21
		[CompilerGenerated]
		internal set { } //Length: 28
	}

	public string Guid
	{
		 get { } //Length: 197
		 set { } //Length: 79
	}

	public bool IsEmpty
	{
		 get { } //Length: 33
	}

	public bool IsSubAsset
	{
		 get { } //Length: 88
	}

	internal AsyncOperationHandle<Object[]> PreloadAsyncOperation
	{
		[CompilerGenerated]
		internal get { } //Length: 21
		[CompilerGenerated]
		internal set { } //Length: 28
	}

	public string SubAssetName
	{
		 get { } //Length: 207
	}

	internal AssetTableEntry() { }

	public string get_Address() { }

	[CompilerGenerated]
	internal AsyncOperationHandle get_AsyncOperation() { }

	public string get_Guid() { }

	public bool get_IsEmpty() { }

	public bool get_IsSubAsset() { }

	[CompilerGenerated]
	internal AsyncOperationHandle<Object[]> get_PreloadAsyncOperation() { }

	public string get_SubAssetName() { }

	internal Type GetExpectedType() { }

	public void RemoveFromTable() { }

	public void set_Address(string value) { }

	[CompilerGenerated]
	internal void set_AsyncOperation(AsyncOperationHandle value) { }

	public void set_Guid(string value) { }

	[CompilerGenerated]
	internal void set_PreloadAsyncOperation(AsyncOperationHandle<Object[]> value) { }

	public void SetAssetOverride(T asset) { }

}

