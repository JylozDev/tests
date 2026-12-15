namespace Game.Global.ImprisonmentYears;

public class ImprisonmentYearsByDataModel : IImprisonmentYearsReadonlyModel
{
	private readonly IPrimitiveData<Int32> _imprisonmentYearsData; //Field offset: 0x10

	public override int Value
	{
		 get { } //Length: 70
	}

	public ImprisonmentYearsByDataModel(IPrimitiveData<Int32> imprisonmentYearsData) { }

	public override int get_Value() { }

}

