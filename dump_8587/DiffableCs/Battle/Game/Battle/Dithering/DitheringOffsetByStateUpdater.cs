namespace Game.Battle.Dithering;

public class DitheringOffsetByStateUpdater : IUpdater
{
	private static readonly float _heightStanding; //Field offset: 0x0
	private static readonly float _heightDowned; //Field offset: 0x4
	private static readonly float _heightCrouching; //Field offset: 0x8
	private readonly CharacterCrouchModel _crouch; //Field offset: 0x10
	private readonly IBattleCharacterStateModel _state; //Field offset: 0x18
	private readonly DitheringModel _dithering; //Field offset: 0x20
	private readonly KnockdownModel _knockdown; //Field offset: 0x28
	private float _height; //Field offset: 0x30

	private static DitheringOffsetByStateUpdater() { }

	public DitheringOffsetByStateUpdater(CharacterCrouchModel crouch, IBattleCharacterStateModel state, DitheringModel dithering, KnockdownModel knockdown) { }

	private float GetTargetHeight() { }

	public override void Update() { }

}

