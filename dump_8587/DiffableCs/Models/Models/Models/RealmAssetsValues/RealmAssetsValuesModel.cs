namespace Models.Models.RealmAssetsValues;

public class RealmAssetsValuesModel
{
	private readonly RealmAssetsValuesData _realmAssetsValues; //Field offset: 0x10

	private int AssetsValue
	{
		private get { } //Length: 7
	}

	public int BribeValue
	{
		 get { } //Length: 79
	}

	public int ClanValue
	{
		 get { } //Length: 79
	}

	public int ClearCash
	{
		 get { } //Length: 79
	}

	public int ImmovableValue
	{
		 get { } //Length: 79
	}

	public bool IsVipActive
	{
		 get { } //Length: 79
	}

	public int LandValue
	{
		 get { } //Length: 79
	}

	public int ThingsValue
	{
		 get { } //Length: 79
	}

	public int TotalValue
	{
		 get { } //Length: 110
	}

	public int VehiclesValue
	{
		 get { } //Length: 79
	}

	public int VendorTreeValue
	{
		 get { } //Length: 79
	}

	public RealmAssetsValuesModel(RealmAssetsValuesData realmAssetsValues) { }

	public void AddBribeValue(int value) { }

	private int CalculateAssetsValue() { }

	public void Clear() { }

	private int get_AssetsValue() { }

	public int get_BribeValue() { }

	public int get_ClanValue() { }

	public int get_ClearCash() { }

	public int get_ImmovableValue() { }

	public bool get_IsVipActive() { }

	public int get_LandValue() { }

	public int get_ThingsValue() { }

	public int get_TotalValue() { }

	public int get_VehiclesValue() { }

	public int get_VendorTreeValue() { }

	public void Set(RealmAssetsValuesCounter counter, int clearCash, bool isVipActive) { }

}

