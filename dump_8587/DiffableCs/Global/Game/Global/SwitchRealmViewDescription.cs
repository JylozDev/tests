namespace Game.Global;

public class SwitchRealmViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private AssetReferenceT<GameObject> _keyboardRealmEntryView; //Field offset: 0x18
	[SerializeField]
	private AssetReferenceT<GameObject> _touchRealmEntryView; //Field offset: 0x20
	[SerializeField]
	private AssetReferenceT<GameObject> _keyboardSwitchRealmDialogView; //Field offset: 0x28
	[SerializeField]
	private AssetReferenceT<GameObject> _touchSwitchRealmDialogView; //Field offset: 0x30
	[SerializeField]
	private AssetReferenceT<GameObject> _keyboardScheduleTooltipTimeView; //Field offset: 0x38
	[SerializeField]
	private AssetReferenceT<GameObject> _touchScheduleTooltipTimeView; //Field offset: 0x40
	[SerializeField]
	private AssetReferenceT<GameObject> _keyboardFriendsTooltipLineView; //Field offset: 0x48
	[SerializeField]
	private AssetReferenceT<GameObject> _touchFriendsTooltipLineView; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private SwitchRealmLocalization <SwitchRealmLocalization>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private RealmNamesViewDescription <RealmNamesViewDescription>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private RegionNamesViewDescription <RegionNamesViewDescription>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	[TimestampToDateTime]
	private int <TimeRealmOldThreshold>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private int <FriendsTooltipNicknamesCount>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private PooledLoadedComponentContent<RealmEntryView> <KeyboardRealmEntryView>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private PooledLoadedComponentContent<RealmEntryView> <TouchRealmEntryView>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private LoadedComponentContent<KeyboardSwitchRealmDialogView> <KeyboardSwitchRealmDialogView>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private LoadedComponentContent<TouchSwitchRealmDialogView> <TouchSwitchRealmDialogView>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private PooledLoadedComponentContent<RealmScheduleTimeView> <KeyboardScheduleTooltipTimeView>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private PooledLoadedComponentContent<RealmScheduleTimeView> <TouchScheduleTooltipTimeView>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private PooledLoadedComponentContent<SwitchRealmFriendsTooltipLineView> <KeyboardFriendsTooltipLineView>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private PooledLoadedComponentContent<SwitchRealmFriendsTooltipLineView> <TouchFriendsTooltipLineView>k__BackingField; //Field offset: 0xB0

	public private int FriendsTooltipNicknamesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private PooledLoadedComponentContent<SwitchRealmFriendsTooltipLineView> KeyboardFriendsTooltipLineView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<RealmEntryView> KeyboardRealmEntryView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<RealmScheduleTimeView> KeyboardScheduleTooltipTimeView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LoadedComponentContent<KeyboardSwitchRealmDialogView> KeyboardSwitchRealmDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RealmNamesViewDescription RealmNamesViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RegionNamesViewDescription RegionNamesViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SwitchRealmLocalization SwitchRealmLocalization
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int TimeRealmOldThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private PooledLoadedComponentContent<SwitchRealmFriendsTooltipLineView> TouchFriendsTooltipLineView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<RealmEntryView> TouchRealmEntryView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private PooledLoadedComponentContent<RealmScheduleTimeView> TouchScheduleTooltipTimeView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LoadedComponentContent<TouchSwitchRealmDialogView> TouchSwitchRealmDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public SwitchRealmViewDescription() { }

	[CompilerGenerated]
	public int get_FriendsTooltipNicknamesCount() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SwitchRealmFriendsTooltipLineView> get_KeyboardFriendsTooltipLineView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RealmEntryView> get_KeyboardRealmEntryView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RealmScheduleTimeView> get_KeyboardScheduleTooltipTimeView() { }

	[CompilerGenerated]
	public LoadedComponentContent<KeyboardSwitchRealmDialogView> get_KeyboardSwitchRealmDialogView() { }

	[CompilerGenerated]
	public RealmNamesViewDescription get_RealmNamesViewDescription() { }

	[CompilerGenerated]
	public RegionNamesViewDescription get_RegionNamesViewDescription() { }

	[CompilerGenerated]
	public SwitchRealmLocalization get_SwitchRealmLocalization() { }

	[CompilerGenerated]
	public int get_TimeRealmOldThreshold() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<SwitchRealmFriendsTooltipLineView> get_TouchFriendsTooltipLineView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RealmEntryView> get_TouchRealmEntryView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RealmScheduleTimeView> get_TouchScheduleTooltipTimeView() { }

	[CompilerGenerated]
	public LoadedComponentContent<TouchSwitchRealmDialogView> get_TouchSwitchRealmDialogView() { }

	[CompilerGenerated]
	private void set_FriendsTooltipNicknamesCount(int value) { }

	[CompilerGenerated]
	private void set_KeyboardFriendsTooltipLineView(PooledLoadedComponentContent<SwitchRealmFriendsTooltipLineView> value) { }

	[CompilerGenerated]
	private void set_KeyboardRealmEntryView(PooledLoadedComponentContent<RealmEntryView> value) { }

	[CompilerGenerated]
	private void set_KeyboardScheduleTooltipTimeView(PooledLoadedComponentContent<RealmScheduleTimeView> value) { }

	[CompilerGenerated]
	private void set_KeyboardSwitchRealmDialogView(LoadedComponentContent<KeyboardSwitchRealmDialogView> value) { }

	[CompilerGenerated]
	private void set_RealmNamesViewDescription(RealmNamesViewDescription value) { }

	[CompilerGenerated]
	private void set_RegionNamesViewDescription(RegionNamesViewDescription value) { }

	[CompilerGenerated]
	private void set_SwitchRealmLocalization(SwitchRealmLocalization value) { }

	[CompilerGenerated]
	private void set_TimeRealmOldThreshold(int value) { }

	[CompilerGenerated]
	private void set_TouchFriendsTooltipLineView(PooledLoadedComponentContent<SwitchRealmFriendsTooltipLineView> value) { }

	[CompilerGenerated]
	private void set_TouchRealmEntryView(PooledLoadedComponentContent<RealmEntryView> value) { }

	[CompilerGenerated]
	private void set_TouchScheduleTooltipTimeView(PooledLoadedComponentContent<RealmScheduleTimeView> value) { }

	[CompilerGenerated]
	private void set_TouchSwitchRealmDialogView(LoadedComponentContent<TouchSwitchRealmDialogView> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

