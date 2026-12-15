namespace Models.Models.WeaponModel;

public interface IWeaponModel
{

	public bool HasValue
	{
		 get { } //Length: 0
	}

	public WeaponDescription Value
	{
		 get { } //Length: 0
	}

	public bool get_HasValue() { }

	public WeaponDescription get_Value() { }

}

