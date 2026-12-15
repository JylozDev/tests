namespace Models.Models.VehicleOwner;

public class VehicleOwnerModel
{
	private readonly IPrimitiveData<Int64> _ownerPublicId; //Field offset: 0x10
	private readonly long _emptyPublicId; //Field offset: 0x18
	private readonly string _emptyPrivateId; //Field offset: 0x20
	private string _ownerPrivateId; //Field offset: 0x28

	public bool IsHaveOwner
	{
		 get { } //Length: 78
	}

	public string OwnerPrivateId
	{
		 get { } //Length: 5
	}

	public long OwnerPublicId
	{
		 get { } //Length: 70
	}

	public VehicleOwnerModel(IPrimitiveData<Int64> ownerPublicId, long emptyPublicId, string emptyPrivateId) { }

	public void Clear() { }

	public bool get_IsHaveOwner() { }

	public string get_OwnerPrivateId() { }

	public long get_OwnerPublicId() { }

	public void Set(string ownerPrivateId, long ownerPublicId) { }

}

