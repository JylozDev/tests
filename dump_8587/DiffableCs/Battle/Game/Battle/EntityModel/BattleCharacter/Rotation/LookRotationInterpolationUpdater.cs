namespace Game.Battle.EntityModel.BattleCharacter.Rotation;

public class LookRotationInterpolationUpdater : IUpdater
{
	private readonly IDataTickModel _dataTickModel; //Field offset: 0x10
	private readonly LookDirectionModel _lookDirection; //Field offset: 0x18
	private readonly CharacterRotationModel _rotation; //Field offset: 0x20
	private readonly RotationTimeline _lookRotationTimeline; //Field offset: 0x28
	private readonly TimeModel _timeModel; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38
	private long _tickIndex; //Field offset: 0x40

	public LookRotationInterpolationUpdater(IDataTickModel dataTickModel, LookDirectionModel lookDirection, CharacterRotationModel rotation, RotationTimeline lookRotationTimeline, TimeModel timeModel, INow now) { }

	public override void Update() { }

}

