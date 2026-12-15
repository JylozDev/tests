namespace Models.References.VendorTree;

public class VendorTreeComputedConfig
{
	private readonly RealmVersionedValues<RealmVersionedValue`1<VendorTreeVersionComputedConfig>> _versionConfigs; //Field offset: 0x10

	public VendorTreeComputedConfig(ReadOnlyEnum<VendorTreeNodeDescription> vendorTreeNodes, VendorTreeConfig vendorTreeConfig, RealmVersionedDescriptionValues realmVersions) { }

	private static RealmVersionedValues<RealmVersionedValue`1<VendorTreeVersionComputedConfig>> BuildVersionConfigs(ReadOnlyEnum<VendorTreeNodeDescription> vendorTreeNodes, VendorTreeConfig vendorTreeConfig, RealmVersionedDescriptionValues realmVersions) { }

	public VendorTreeVersionComputedConfig GetVersionConfig(RealmVersion realmVersion) { }

}

