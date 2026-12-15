namespace Models.HitBox.Arg;

public class BlendTreeArg : EnumItem
{
	private static readonly Enum<BlendTreeArg> _enum; //Field offset: 0x0
	public static readonly BlendTreeArg Crouch; //Field offset: 0x8
	public static readonly BlendTreeArg MoveModeX; //Field offset: 0x10
	public static readonly BlendTreeArg MoveModeY; //Field offset: 0x18
	public static readonly BlendTreeArg RelativeVelocityDirectionX; //Field offset: 0x20
	public static readonly BlendTreeArg RelativeVelocityDirectionY; //Field offset: 0x28
	public static readonly BlendTreeArg Armed; //Field offset: 0x30
	public static readonly BlendTreeArg VehicleInputX; //Field offset: 0x38
	public static readonly BlendTreeArg VehicleInputY; //Field offset: 0x40
	public static readonly BlendTreeArg VehicleInputZ; //Field offset: 0x48
	public static readonly BlendTreeArg KnockoutDirectionX; //Field offset: 0x50
	public static readonly BlendTreeArg KnockoutDirectionY; //Field offset: 0x58
	public static readonly BlendTreeArg Sprint; //Field offset: 0x60
	public static readonly BlendTreeArg AimY; //Field offset: 0x68
	public static readonly BlendTreeArg Boxing; //Field offset: 0x70
	private readonly Func<Int64, BattleCharacterModel, WorldEntitiesModel, Single> _calculateFunc; //Field offset: 0x20

	public static ReadOnlyEnum<BlendTreeArg> Enum
	{
		 get { } //Length: 78
	}

	private static BlendTreeArg() { }

	private BlendTreeArg(string id, Func<Int64, BattleCharacterModel, WorldEntitiesModel, Single> calculateFunc) { }

	public float Calculate(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel) { }

	public static ReadOnlyEnum<BlendTreeArg> get_Enum() { }

}

