namespace Models.Models.RegionUserEOS;

public class RegionUserEOSModel
{
	private readonly IPrimitiveData<Boolean> _isRequesting; //Field offset: 0x10
	private readonly IPrimitiveData<String> _productUserId; //Field offset: 0x18
	private readonly IPrimitiveData<Int64> _setProductUserIdCooldownEndTs; //Field offset: 0x20

	public bool IsRequesting
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public string ProductUserId
	{
		 get { } //Length: 70
		 set { } //Length: 12
	}

	public long SetProductUserIdCooldownEndTs
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public RegionUserEOSModel(IPrimitiveData<Boolean> isRequesting, IPrimitiveData<String> productUserId, IPrimitiveData<Int64> setProductUserIdCooldownEndTs) { }

	public bool get_IsRequesting() { }

	public string get_ProductUserId() { }

	public long get_SetProductUserIdCooldownEndTs() { }

	public void set_IsRequesting(bool value) { }

	public void set_ProductUserId(string value) { }

	public void set_SetProductUserIdCooldownEndTs(long value) { }

}

