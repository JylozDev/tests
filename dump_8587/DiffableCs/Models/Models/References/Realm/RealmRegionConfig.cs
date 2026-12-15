namespace Models.References.Realm;

[BinarySerializable]
public class RealmRegionConfig
{
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<RealmTypeDescription, RealmScheduleConfig>> <ScheduleConfigByRealmTypeLazy>k__BackingField; //Field offset: 0x10

	public IReadOnlyDictionary<RealmTypeDescription, RealmScheduleConfig> ScheduleConfigByRealmType
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<RealmTypeDescription, RealmScheduleConfig>> ScheduleConfigByRealmTypeLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmRegionConfig(Lazy<IReadOnlyDictionary`2<RealmTypeDescription, RealmScheduleConfig>> scheduleConfigByRealmTypeLazy) { }

	public IReadOnlyDictionary<RealmTypeDescription, RealmScheduleConfig> get_ScheduleConfigByRealmType() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<RealmTypeDescription, RealmScheduleConfig>> get_ScheduleConfigByRealmTypeLazy() { }

}

