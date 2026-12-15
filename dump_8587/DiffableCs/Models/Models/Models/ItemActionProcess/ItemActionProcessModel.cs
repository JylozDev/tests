namespace Models.Models.ItemActionProcess;

public class ItemActionProcessModel
{
	private readonly IPrimitiveData<ItemActionTypeDescription> _itemActionType; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _castProcess; //Field offset: 0x18
	private readonly IPrimitiveData<Int64> _processEndTs; //Field offset: 0x20

	public ItemActionTypeDescription ActionType
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public long CastEndTs
	{
		 get { } //Length: 70
	}

	public bool IsInCast
	{
		 get { } //Length: 172
	}

	public bool IsInPostCast
	{
		 get { } //Length: 174
	}

	public long PostCastEndTs
	{
		 get { } //Length: 70
	}

	public ItemActionProcessModel(IPrimitiveData<ItemActionTypeDescription> itemActionType, IPrimitiveData<Boolean> castProcess, IPrimitiveData<Int64> processEndTs) { }

	public void Clear() { }

	public void ClearActionType() { }

	public void ClearCast() { }

	public void ClearPostCast() { }

	public ItemActionTypeDescription get_ActionType() { }

	public long get_CastEndTs() { }

	public bool get_IsInCast() { }

	public bool get_IsInPostCast() { }

	public long get_PostCastEndTs() { }

	public void set_ActionType(ItemActionTypeDescription value) { }

	public void SetCast(long castEndTs) { }

	public void SetPostCast(long postCastEndTs) { }

}

