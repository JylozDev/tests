namespace Game.Battle.CustomizationInteraction;

public class CustomizationInteractionView : MonoBehaviour, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterNavigationTabs <NavigationTab>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private IdentifiedProperty<CharacterTabDescription> _characterTab; //Field offset: 0x38
	[CompilerGenerated]
	private CharacterTabDescription <MaleTab>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private CharacterTabDescription <FemaleTab>k__BackingField; //Field offset: 0x48

	public private CharacterTabDescription FemaleTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsCharacterTabSpecified
	{
		 get { } //Length: 19
	}

	public private CharacterTabDescription MaleTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform MarkerRoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterNavigationTabs NavigationTab
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CustomizationInteractionView() { }

	[CompilerGenerated]
	public CharacterTabDescription get_FemaleTab() { }

	public bool get_IsCharacterTabSpecified() { }

	[CompilerGenerated]
	public CharacterTabDescription get_MaleTab() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	[CompilerGenerated]
	public SkinCenterNavigationTabs get_NavigationTab() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_FemaleTab(CharacterTabDescription value) { }

	[CompilerGenerated]
	private void set_MaleTab(CharacterTabDescription value) { }

	[CompilerGenerated]
	private void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	private void set_NavigationTab(SkinCenterNavigationTabs value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

}

