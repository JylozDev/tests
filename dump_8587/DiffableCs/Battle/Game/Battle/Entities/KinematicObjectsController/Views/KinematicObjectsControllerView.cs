namespace Game.Battle.Entities.KinematicObjectsController.Views;

public class KinematicObjectsControllerView : MonoBehaviour, ISerializationCallbackReceiver
{
	[SerializeField]
	public KinematicObjectsControllerKinematicObjectData[] KinematicObjects; //Field offset: 0x20
	[SerializeField]
	public Transform InteractPoint; //Field offset: 0x28
	[SerializeField]
	public LocalizedString Name; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <VehicleTargetObjectView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <CharacterTargetObjectView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[HideInInspector]
	[SerializeField]
	private IdentifiedProperty<KinematicObjectMovementStateDescription> <PortalClosedStateHide>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private KinematicObjectMovementStateDescription <PortalClosedState>k__BackingField; //Field offset: 0x50

	public TargetObjectView CharacterTargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private KinematicObjectMovementStateDescription PortalClosedState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IdentifiedProperty<KinematicObjectMovementStateDescription> PortalClosedStateHide
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TargetObjectView VehicleTargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public KinematicObjectsControllerView() { }

	[CompilerGenerated]
	public TargetObjectView get_CharacterTargetObjectView() { }

	[CompilerGenerated]
	public KinematicObjectMovementStateDescription get_PortalClosedState() { }

	[CompilerGenerated]
	private IdentifiedProperty<KinematicObjectMovementStateDescription> get_PortalClosedStateHide() { }

	[CompilerGenerated]
	public TargetObjectView get_VehicleTargetObjectView() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	public void set_CharacterTargetObjectView(TargetObjectView value) { }

	[CompilerGenerated]
	private void set_PortalClosedState(KinematicObjectMovementStateDescription value) { }

	[CompilerGenerated]
	public void set_PortalClosedStateHide(IdentifiedProperty<KinematicObjectMovementStateDescription> value) { }

	[CompilerGenerated]
	public void set_VehicleTargetObjectView(TargetObjectView value) { }

}

