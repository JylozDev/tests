namespace Models.ReferencesProject.Descriptions.Realm;

public static class RealmTypeDescriptions
{
	private static readonly Enum<RealmTypeDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly RealmTypeDescription <Tier0>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly RealmTypeDescription <Tier1>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<RealmTypeDescription> Enum
	{
		 get { } //Length: 78
	}

	public static RealmTypeDescription Tier0
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static RealmTypeDescription Tier1
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static RealmTypeDescriptions() { }

	public static ReadOnlyEnum<RealmTypeDescription> get_Enum() { }

	[CompilerGenerated]
	public static RealmTypeDescription get_Tier0() { }

	[CompilerGenerated]
	public static RealmTypeDescription get_Tier1() { }

	private static RealmTypeDescription New(string id, int requiredImprisonmentYears, int requiredTransactionsTotalUsd, bool requiredSecureBoot, bool requiredCryptoProcessor) { }

}

