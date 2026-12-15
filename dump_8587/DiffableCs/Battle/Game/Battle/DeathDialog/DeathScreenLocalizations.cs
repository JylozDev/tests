namespace Game.Battle.DeathDialog;

public class DeathScreenLocalizations : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ArrestTitle>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ArrestDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <DeadTitle>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <DeadByPlayerWithoutLossLootDescription>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <DeadSurrenderedByCopDescription>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <BribeTitle>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Text<String> <BribeDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <LeaveBattleTitle>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <AtHomeRespawnTitle>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <EmptyPlotRespawnTitle>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private LocationRespawnLocalization[] <LocationsRespawns>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private MainBuildingSlotLocalization[] <MainBuildingRespawns>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private OutBuildingSlotLocalization[] <OutBuildingsRespawns>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private TargetBattlesLocalization[] <TargetBattlesRespawns>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private ReadOnlyDictionary<LocationDescription, LocalizedString> <LocationsRespawnsDictionary>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private ReadOnlyDictionary<String, LocalizedString> <MainBuildingRespawnsDictionary>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private ReadOnlyDictionary<OutbuildingSlotDescription, LocalizedString> <OutBuildingsRespawnsDictionary>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private ReadOnlyDictionary<UserTargetBattleDescription, LocalizedString> <TargetBattlesRespawnsDictionary>k__BackingField; //Field offset: 0xA0
	private readonly Dictionary<LocationDescription, LocalizedString> _locationsRespawnsDictionary; //Field offset: 0xA8
	private readonly Dictionary<String, LocalizedString> _mainBuildingRespawnsDictionary; //Field offset: 0xB0
	private readonly Dictionary<OutbuildingSlotDescription, LocalizedString> _outBuildingsRespawnsDictionary; //Field offset: 0xB8
	private readonly Dictionary<UserTargetBattleDescription, LocalizedString> _targetBattlesRespawnsDictionary; //Field offset: 0xC0

	public private LocalizedString ArrestDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString ArrestTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString AtHomeRespawnTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text<String> BribeDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString BribeTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString DeadByPlayerWithoutLossLootDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString DeadSurrenderedByCopDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString DeadTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString EmptyPlotRespawnTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString LeaveBattleTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private LocationRespawnLocalization[] LocationsRespawns
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnlyDictionary<LocationDescription, LocalizedString> LocationsRespawnsDictionary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private MainBuildingSlotLocalization[] MainBuildingRespawns
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnlyDictionary<String, LocalizedString> MainBuildingRespawnsDictionary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private OutBuildingSlotLocalization[] OutBuildingsRespawns
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnlyDictionary<OutbuildingSlotDescription, LocalizedString> OutBuildingsRespawnsDictionary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private TargetBattlesLocalization[] TargetBattlesRespawns
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private ReadOnlyDictionary<UserTargetBattleDescription, LocalizedString> TargetBattlesRespawnsDictionary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public DeathScreenLocalizations() { }

	[CompilerGenerated]
	public LocalizedString get_ArrestDescription() { }

	[CompilerGenerated]
	public LocalizedString get_ArrestTitle() { }

	[CompilerGenerated]
	public LocalizedString get_AtHomeRespawnTitle() { }

	[CompilerGenerated]
	public Text<String> get_BribeDescription() { }

	[CompilerGenerated]
	public LocalizedString get_BribeTitle() { }

	[CompilerGenerated]
	public LocalizedString get_DeadByPlayerWithoutLossLootDescription() { }

	[CompilerGenerated]
	public LocalizedString get_DeadSurrenderedByCopDescription() { }

	[CompilerGenerated]
	public LocalizedString get_DeadTitle() { }

	[CompilerGenerated]
	public LocalizedString get_EmptyPlotRespawnTitle() { }

	[CompilerGenerated]
	public LocalizedString get_LeaveBattleTitle() { }

	[CompilerGenerated]
	private LocationRespawnLocalization[] get_LocationsRespawns() { }

	[CompilerGenerated]
	public ReadOnlyDictionary<LocationDescription, LocalizedString> get_LocationsRespawnsDictionary() { }

	[CompilerGenerated]
	private MainBuildingSlotLocalization[] get_MainBuildingRespawns() { }

	[CompilerGenerated]
	public ReadOnlyDictionary<String, LocalizedString> get_MainBuildingRespawnsDictionary() { }

	[CompilerGenerated]
	private OutBuildingSlotLocalization[] get_OutBuildingsRespawns() { }

	[CompilerGenerated]
	public ReadOnlyDictionary<OutbuildingSlotDescription, LocalizedString> get_OutBuildingsRespawnsDictionary() { }

	[CompilerGenerated]
	private TargetBattlesLocalization[] get_TargetBattlesRespawns() { }

	[CompilerGenerated]
	public ReadOnlyDictionary<UserTargetBattleDescription, LocalizedString> get_TargetBattlesRespawnsDictionary() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_ArrestDescription(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ArrestTitle(LocalizedString value) { }

	[CompilerGenerated]
	private void set_AtHomeRespawnTitle(LocalizedString value) { }

	[CompilerGenerated]
	private void set_BribeDescription(Text<String> value) { }

	[CompilerGenerated]
	private void set_BribeTitle(LocalizedString value) { }

	[CompilerGenerated]
	private void set_DeadByPlayerWithoutLossLootDescription(LocalizedString value) { }

	[CompilerGenerated]
	private void set_DeadSurrenderedByCopDescription(LocalizedString value) { }

	[CompilerGenerated]
	private void set_DeadTitle(LocalizedString value) { }

	[CompilerGenerated]
	private void set_EmptyPlotRespawnTitle(LocalizedString value) { }

	[CompilerGenerated]
	private void set_LeaveBattleTitle(LocalizedString value) { }

	[CompilerGenerated]
	private void set_LocationsRespawns(LocationRespawnLocalization[] value) { }

	[CompilerGenerated]
	private void set_LocationsRespawnsDictionary(ReadOnlyDictionary<LocationDescription, LocalizedString> value) { }

	[CompilerGenerated]
	private void set_MainBuildingRespawns(MainBuildingSlotLocalization[] value) { }

	[CompilerGenerated]
	private void set_MainBuildingRespawnsDictionary(ReadOnlyDictionary<String, LocalizedString> value) { }

	[CompilerGenerated]
	private void set_OutBuildingsRespawns(OutBuildingSlotLocalization[] value) { }

	[CompilerGenerated]
	private void set_OutBuildingsRespawnsDictionary(ReadOnlyDictionary<OutbuildingSlotDescription, LocalizedString> value) { }

	[CompilerGenerated]
	private void set_TargetBattlesRespawns(TargetBattlesLocalization[] value) { }

	[CompilerGenerated]
	private void set_TargetBattlesRespawnsDictionary(ReadOnlyDictionary<UserTargetBattleDescription, LocalizedString> value) { }

}

