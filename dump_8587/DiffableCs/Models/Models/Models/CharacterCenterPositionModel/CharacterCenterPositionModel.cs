namespace Models.Models.CharacterCenterPositionModel;

public class CharacterCenterPositionModel : IPositionModel
{
	private readonly IPositionModel _positionModel; //Field offset: 0x10
	private readonly CrouchModel _crouchModel; //Field offset: 0x18
	private readonly PhysicsCharacterConfig _physicsCharacterConfig; //Field offset: 0x20
	private readonly KnockoutModel _knockoutModel; //Field offset: 0x28

	private float Length
	{
		private get { } //Length: 94
	}

	public override float X
	{
		 get { } //Length: 70
	}

	public override float Y
	{
		 get { } //Length: 169
	}

	public override float Z
	{
		 get { } //Length: 73
	}

	public CharacterCenterPositionModel(IPositionModel positionModel, CrouchModel crouchModel, PhysicsCharacterConfig physicsCharacterConfig, KnockoutModel knockoutModel) { }

	private float get_Length() { }

	public override float get_X() { }

	public override float get_Y() { }

	public override float get_Z() { }

}

