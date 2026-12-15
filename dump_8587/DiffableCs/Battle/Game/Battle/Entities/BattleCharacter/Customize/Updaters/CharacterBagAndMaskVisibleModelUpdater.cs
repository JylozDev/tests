namespace Game.Battle.Entities.BattleCharacter.Customize.Updaters;

public class CharacterBagAndMaskVisibleModelUpdater : IUpdater
{
	private const int _maskVisibleEndTs = 1450; //Field offset: 0x0
	private readonly CharacterCustomizationModel _characterCustomizationModel; //Field offset: 0x10
	private readonly IPrimitiveModel<PlayerRoleDescription> _role; //Field offset: 0x18
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x20
	private readonly BecomeRobberModel _becomeRobberModel; //Field offset: 0x28
	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x30
	private readonly CharacterPoliceBodiesViewDescription _characterCopBodiesViewDescription; //Field offset: 0x38
	private readonly ICustomizationModel _customizationModel; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48
	private BattleCharacterState _state; //Field offset: 0x50

	public CharacterBagAndMaskVisibleModelUpdater(BattleCharacterModel battleCharacterModel, CharacterCustomizationModel characterCustomizationModel, INow now, CharacterPoliceBodiesViewDescription characterCopBodiesViewDescription, ICustomizationModel customizationModel) { }

	public override void Update() { }

}

