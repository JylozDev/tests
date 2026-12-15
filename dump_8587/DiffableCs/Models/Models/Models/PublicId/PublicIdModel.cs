namespace Models.Models.PublicId;

public class PublicIdModel
{
	private readonly IPrimitiveData<Boolean> _isRegistering; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _isUnbinding; //Field offset: 0x18
	private readonly IPrimitiveData<Int64> _publicId; //Field offset: 0x20
	private readonly IPrimitiveData<String> _name; //Field offset: 0x28

	public bool HasPublicId
	{
		 get { } //Length: 77
	}

	public bool IsInProcess
	{
		 get { } //Length: 133
	}

	public bool IsRegistering
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public bool IsUnbinding
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public string Name
	{
		 get { } //Length: 70
	}

	public long PublicId
	{
		 get { } //Length: 70
	}

	public PublicIdModel(IPrimitiveData<Boolean> isRegistering, IPrimitiveData<Boolean> isUnbinding, IPrimitiveData<Int64> publicId, IPrimitiveData<String> name) { }

	public bool get_HasPublicId() { }

	public bool get_IsInProcess() { }

	public bool get_IsRegistering() { }

	public bool get_IsUnbinding() { }

	public string get_Name() { }

	public long get_PublicId() { }

	public void Set(long publicId, string name) { }

	public void set_IsRegistering(bool value) { }

	public void set_IsUnbinding(bool value) { }

	public void Unset() { }

	public void UpdateName(string name) { }

}

