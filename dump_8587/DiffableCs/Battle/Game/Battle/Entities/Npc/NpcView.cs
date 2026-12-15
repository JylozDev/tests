namespace Game.Battle.Entities.Npc;

public class NpcView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <ColliderDefaultTransform>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Transform <ColliderKnockoutTransform>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private VigilantNpcView _vigilant; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private bool <IsVigilant>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private bool <IsTrader>k__BackingField; //Field offset: 0x41
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Nickname>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private InventoryFilterViewDescription[] <Filters>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private bool <IsUnique>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private NpcUniqueAnimatorView <UniqueAnimatorView>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Transform <FootPositionTransform>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private TalkDialogSceneView <TalkDialogSceneView>k__BackingField; //Field offset: 0x78
	[SerializeField]
	private IdentifiedProperty<TalkDescription> _talkDescription; //Field offset: 0x80

	public private Transform ColliderDefaultTransform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform ColliderKnockoutTransform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryFilterViewDescription[] Filters
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform FootPositionTransform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IsTrader
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsUnique
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsVigilant
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Transform MarkerRoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Nickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TalkDescription Talk
	{
		 get { } //Length: 106
	}

	public private TalkDialogSceneView TalkDialogSceneView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NpcUniqueAnimatorView UniqueAnimatorView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public NpcView() { }

	[CompilerGenerated]
	public Transform get_ColliderDefaultTransform() { }

	[CompilerGenerated]
	public Transform get_ColliderKnockoutTransform() { }

	[CompilerGenerated]
	public InventoryFilterViewDescription[] get_Filters() { }

	[CompilerGenerated]
	public Transform get_FootPositionTransform() { }

	[CompilerGenerated]
	public bool get_IsTrader() { }

	[CompilerGenerated]
	public bool get_IsUnique() { }

	[CompilerGenerated]
	public bool get_IsVigilant() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	[CompilerGenerated]
	public LocalizedString get_Nickname() { }

	public TalkDescription get_Talk() { }

	[CompilerGenerated]
	public TalkDialogSceneView get_TalkDialogSceneView() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	public NpcUniqueAnimatorView get_UniqueAnimatorView() { }

	[CompilerGenerated]
	private void set_ColliderDefaultTransform(Transform value) { }

	[CompilerGenerated]
	private void set_ColliderKnockoutTransform(Transform value) { }

	[CompilerGenerated]
	private void set_Filters(InventoryFilterViewDescription[] value) { }

	[CompilerGenerated]
	private void set_FootPositionTransform(Transform value) { }

	[CompilerGenerated]
	private void set_IsTrader(bool value) { }

	[CompilerGenerated]
	private void set_IsUnique(bool value) { }

	[CompilerGenerated]
	private void set_IsVigilant(bool value) { }

	[CompilerGenerated]
	private void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	private void set_Nickname(LocalizedString value) { }

	[CompilerGenerated]
	private void set_TalkDialogSceneView(TalkDialogSceneView value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

	[CompilerGenerated]
	private void set_UniqueAnimatorView(NpcUniqueAnimatorView value) { }

	public bool TryGetVigilantView(out VigilantNpcView vigilant) { }

}

