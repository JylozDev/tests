namespace Game.Battle.Equipment.ThrowableItem;

public class ThrowableItemViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<ThrowableItemDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private AssetReference _usableItem3p; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Switch <ItemTypeSwitch>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private PoseIK <FingerAndItemPoseMan>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private PoseIK <FingerAndItemPoseWoman>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private bool <CharacterSetsPoseCloseToGroundOnUse>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <DroppedItemPositionRootSpace>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <DroppedItemRotationRootSpace>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Event <ThrowPostCast>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private PooledLoadedComponentContent<CharacterUsableItemView> <UsableItem3P>k__BackingField; //Field offset: 0x60

	public private bool CharacterSetsPoseCloseToGroundOnUse
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Vector3 DroppedItemPositionRootSpace
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Vector3 DroppedItemRotationRootSpace
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private PoseIK FingerAndItemPoseMan
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PoseIK FingerAndItemPoseWoman
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<ThrowableItemDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Switch ItemTypeSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event ThrowPostCast
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<CharacterUsableItemView> UsableItem3P
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ThrowableItemViewDescription() { }

	[CompilerGenerated]
	public bool get_CharacterSetsPoseCloseToGroundOnUse() { }

	[CompilerGenerated]
	public Vector3 get_DroppedItemPositionRootSpace() { }

	[CompilerGenerated]
	public Vector3 get_DroppedItemRotationRootSpace() { }

	[CompilerGenerated]
	public PoseIK get_FingerAndItemPoseMan() { }

	[CompilerGenerated]
	public PoseIK get_FingerAndItemPoseWoman() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<ThrowableItemDescription> get_Identified() { }

	[CompilerGenerated]
	public Switch get_ItemTypeSwitch() { }

	[CompilerGenerated]
	public Event get_ThrowPostCast() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CharacterUsableItemView> get_UsableItem3P() { }

	[CompilerGenerated]
	private void set_CharacterSetsPoseCloseToGroundOnUse(bool value) { }

	[CompilerGenerated]
	private void set_DroppedItemPositionRootSpace(Vector3 value) { }

	[CompilerGenerated]
	private void set_DroppedItemRotationRootSpace(Vector3 value) { }

	[CompilerGenerated]
	private void set_FingerAndItemPoseMan(PoseIK value) { }

	[CompilerGenerated]
	private void set_FingerAndItemPoseWoman(PoseIK value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<ThrowableItemDescription> value) { }

	[CompilerGenerated]
	private void set_ItemTypeSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_ThrowPostCast(Event value) { }

	[CompilerGenerated]
	private void set_UsableItem3P(PooledLoadedComponentContent<CharacterUsableItemView> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

