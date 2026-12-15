namespace ClientCore.DataBackups;

[DefaultMember("Item")]
public interface IDataBackups
{

	public ReadOnlyMemory<Byte> Item
	{
		 get { } //Length: 0
	}

	public void Add(long tickIndex, IData data) { }

	public void Clear() { }

	public void CopyLast(long tickIndex) { }

	public ReadOnlyMemory<Byte> get_Item(long tickIndex) { }

	public void RemoveOld(long oldTickIndex) { }

	public bool TryGetLast(out long last) { }

	public bool TryGetOldest(out long tickIndex) { }

}

