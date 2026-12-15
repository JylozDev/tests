namespace Models.Models.DurabilityModel;

public class EquipDurabilityModel : IDurabilityModel
{
	private readonly IPrimitiveData<Int32> _data; //Field offset: 0x10

	public override int Value
	{
		 get { } //Length: 70
		 set { } //Length: 87
	}

	public EquipDurabilityModel(IPrimitiveData<Int32> data) { }

	public override int get_Value() { }

	public override void set_Value(int value) { }

}

