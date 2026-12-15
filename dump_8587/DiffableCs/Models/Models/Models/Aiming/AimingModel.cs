namespace Models.Models.Aiming;

public class AimingModel
{
	private readonly IPrimitiveData<Boolean> _aiming; //Field offset: 0x10

	public bool IsAimed
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public AimingModel(IPrimitiveData<Boolean> aiming) { }

	public bool get_IsAimed() { }

	public void set_IsAimed(bool value) { }

}

