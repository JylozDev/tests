namespace Game.Global.ImprisonmentYears;

public class UserImprisonmentYearsModel : IImprisonmentYearsReadonlyModel
{
	private readonly IInitedModel _regionUserInitedModel; //Field offset: 0x10
	private readonly RegionUserClientData _regionUserData; //Field offset: 0x18
	private readonly UserClientData _userData; //Field offset: 0x20

	public override int Value
	{
		 get { } //Length: 157
	}

	public UserImprisonmentYearsModel(IInitedModel regionUserInitedModel, RegionUserClientData regionUserData, UserClientData userData) { }

	public override int get_Value() { }

}

