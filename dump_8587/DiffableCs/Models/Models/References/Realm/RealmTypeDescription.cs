namespace Models.References.Realm;

[BinarySerializable]
public class RealmTypeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <RequiredImprisonmentYears>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <RequiredTransactionsTotalUsd>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly bool <RequiredSecureBoot>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <RequiredCryptoProcessor>k__BackingField; //Field offset: 0x29

	public bool HasImprisonmentYearsRequirement
	{
		 get { } //Length: 8
	}

	public bool HasTransactionsTotalUsdRequirement
	{
		 get { } //Length: 8
	}

	public bool RequiredCryptoProcessor
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int RequiredImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool RequiredSecureBoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int RequiredTransactionsTotalUsd
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public RealmTypeDescription(string id, int index, int requiredImprisonmentYears, int requiredTransactionsTotalUsd, bool requiredSecureBoot, bool requiredCryptoProcessor) { }

	public bool get_HasImprisonmentYearsRequirement() { }

	public bool get_HasTransactionsTotalUsdRequirement() { }

	[CompilerGenerated]
	public bool get_RequiredCryptoProcessor() { }

	[CompilerGenerated]
	public int get_RequiredImprisonmentYears() { }

	[CompilerGenerated]
	public bool get_RequiredSecureBoot() { }

	[CompilerGenerated]
	public int get_RequiredTransactionsTotalUsd() { }

}

