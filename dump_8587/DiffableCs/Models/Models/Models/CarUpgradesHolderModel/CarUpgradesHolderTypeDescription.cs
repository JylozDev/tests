namespace Models.Models.CarUpgradesHolderModel;

public class CarUpgradesHolderTypeDescription : MyEnumItem
{
	private static readonly Enum<CarUpgradesHolderTypeDescription> _enum; //Field offset: 0x0
	public static readonly CarUpgradesHolderTypeDescription Hood; //Field offset: 0x8
	public static readonly CarUpgradesHolderTypeDescription Undercarriage; //Field offset: 0x10
	public static readonly CarUpgradesHolderTypeDescription Trunk; //Field offset: 0x18

	public static ReadOnlyEnum<CarUpgradesHolderTypeDescription> Enum
	{
		 get { } //Length: 78
	}

	private static CarUpgradesHolderTypeDescription() { }

	private CarUpgradesHolderTypeDescription(string id) { }

	public static ReadOnlyEnum<CarUpgradesHolderTypeDescription> get_Enum() { }

}

