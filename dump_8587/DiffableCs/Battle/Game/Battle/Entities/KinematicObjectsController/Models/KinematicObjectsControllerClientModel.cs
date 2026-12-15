namespace Game.Battle.Entities.KinematicObjectsController.Models;

public class KinematicObjectsControllerClientModel
{
	private const float _minThreshold = 0,01; //Field offset: 0x0
	private const float _maxThreshold = 0,99; //Field offset: 0x0
	[CompilerGenerated]
	private readonly KinematicObjectsControllerNormalizedPositionModel <NormalizedPositionModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private KinematicObjectMovementStateDescription <KinematicObjectsControllerState>k__BackingField; //Field offset: 0x18

	public bool HasState
	{
		 get { } //Length: 9
	}

	public bool IsMoving
	{
		 get { } //Length: 58
	}

	public KinematicObjectMovementStateDescription KinematicObjectsControllerState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public KinematicObjectsControllerNormalizedPositionModel NormalizedPositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public KinematicObjectsControllerClientModel(KinematicObjectsControllerNormalizedPositionModel normalizedPositionModel) { }

	public bool get_HasState() { }

	public bool get_IsMoving() { }

	[CompilerGenerated]
	public KinematicObjectMovementStateDescription get_KinematicObjectsControllerState() { }

	[CompilerGenerated]
	public KinematicObjectsControllerNormalizedPositionModel get_NormalizedPositionModel() { }

	[CompilerGenerated]
	public void set_KinematicObjectsControllerState(KinematicObjectMovementStateDescription value) { }

}

