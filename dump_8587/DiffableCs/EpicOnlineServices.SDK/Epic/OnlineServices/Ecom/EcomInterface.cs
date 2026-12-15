namespace Epic.OnlineServices.Ecom;

public sealed class EcomInterface : Handle
{
	public const int CATALOGITEMID_MAX_LENGTH = 32; //Field offset: 0x0
	public const int GETITEMIMAGEINFOCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int GETITEMRELEASECOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int GETLASTREDEEMEDENTITLEMENTSCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int GETLASTREDEEMENTITLEMENTSRESULTCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int GETOFFERCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int GETOFFERIMAGEINFOCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int GETOFFERITEMCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int GETTRANSACTIONCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int ITEMOWNERSHIP_API_LATEST = 1; //Field offset: 0x0
	public const int KEYIMAGEINFO_API_LATEST = 1; //Field offset: 0x0
	public const int QUERYENTITLEMENTS_API_LATEST = 3; //Field offset: 0x0
	public const int QUERYENTITLEMENTS_MAX_ENTITLEMENT_IDS = 256; //Field offset: 0x0
	public const int QUERYENTITLEMENTTOKEN_API_LATEST = 1; //Field offset: 0x0
	public const int QUERYENTITLEMENTTOKEN_MAX_ENTITLEMENT_IDS = 32; //Field offset: 0x0
	public const int QUERYOFFERS_API_LATEST = 1; //Field offset: 0x0
	public const int QUERYOWNERSHIPBYSANDBOXIDSOPTIONS_API_LATEST = 1; //Field offset: 0x0
	public const int QUERYOWNERSHIPTOKEN_API_LATEST = 2; //Field offset: 0x0
	public const int QUERYOWNERSHIPTOKEN_MAX_CATALOGITEM_IDS = 32; //Field offset: 0x0
	public const int QUERYOWNERSHIP_API_LATEST = 2; //Field offset: 0x0
	public const int QUERYOWNERSHIP_MAX_CATALOG_IDS = 400; //Field offset: 0x0
	public const int QUERYOWNERSHIP_MAX_SANDBOX_IDS = 10; //Field offset: 0x0
	public const int REDEEMENTITLEMENTS_API_LATEST = 2; //Field offset: 0x0
	public const int REDEEMENTITLEMENTS_MAX_IDS = 32; //Field offset: 0x0
	public const int TRANSACTIONID_MAXIMUM_LENGTH = 64; //Field offset: 0x0
	public const int TRANSACTIONID_MAX_LENGTH = 64; //Field offset: 0x0
	public const int GETENTITLEMENTSCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int GETENTITLEMENTSBYNAMECOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int ENTITLEMENT_ENDTIMESTAMP_UNDEFINED = -1; //Field offset: 0x0
	public const int ENTITLEMENT_API_LATEST = 2; //Field offset: 0x0
	public const int CATALOGITEM_API_LATEST = 1; //Field offset: 0x0
	public const int CATALOGITEM_ENTITLEMENTENDTIMESTAMP_UNDEFINED = -1; //Field offset: 0x0
	public const int CATALOGOFFERID_MAX_LENGTH = 32; //Field offset: 0x0
	public const int CATALOGOFFER_API_LATEST = 5; //Field offset: 0x0
	public const int CATALOGOFFER_EFFECTIVEDATETIMESTAMP_UNDEFINED = -1; //Field offset: 0x0
	public const int CATALOGOFFER_EXPIRATIONTIMESTAMP_UNDEFINED = -1; //Field offset: 0x0
	public const int CATALOGOFFER_RELEASEDATETIMESTAMP_UNDEFINED = -1; //Field offset: 0x0
	public const int CATALOGRELEASE_API_LATEST = 1; //Field offset: 0x0
	public const int CHECKOUTENTRY_API_LATEST = 1; //Field offset: 0x0
	public const int CHECKOUT_API_LATEST = 2; //Field offset: 0x0
	public const int CHECKOUT_MAX_ENTRIES = 10; //Field offset: 0x0
	public const int COPYENTITLEMENTBYID_API_LATEST = 2; //Field offset: 0x0
	public const int TRANSACTION_COPYENTITLEMENTBYINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int COPYENTITLEMENTBYINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int COPYITEMBYID_API_LATEST = 1; //Field offset: 0x0
	public const int COPYITEMIMAGEINFOBYINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int COPYITEMRELEASEBYINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int COPYLASTREDEEMEDENTITLEMENTBYINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int COPYLASTREDEEMENTITLEMENTSRESULTBYINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int COPYOFFERBYID_API_LATEST = 3; //Field offset: 0x0
	public const int COPYOFFERBYINDEX_API_LATEST = 3; //Field offset: 0x0
	public const int COPYOFFERIMAGEINFOBYINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int COPYOFFERITEMBYINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int COPYTRANSACTIONBYID_API_LATEST = 1; //Field offset: 0x0
	public const int COPYTRANSACTIONBYINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int ENTITLEMENTID_MAX_LENGTH = 32; //Field offset: 0x0
	public const int COPYENTITLEMENTBYNAMEANDINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int TRANSACTION_GETENTITLEMENTSCOUNT_API_LATEST = 1; //Field offset: 0x0

	public EcomInterface() { }

	public EcomInterface(IntPtr innerHandle) { }

	public void Checkout(ref CheckoutOptions options, object clientData, OnCheckoutCallback completionDelegate) { }

	public Result CopyEntitlementById(ref CopyEntitlementByIdOptions options, out Nullable<Entitlement>& outEntitlement) { }

	public Result CopyEntitlementByIndex(ref CopyEntitlementByIndexOptions options, out Nullable<Entitlement>& outEntitlement) { }

	public Result CopyEntitlementByNameAndIndex(ref CopyEntitlementByNameAndIndexOptions options, out Nullable<Entitlement>& outEntitlement) { }

	public Result CopyItemById(ref CopyItemByIdOptions options, out Nullable<CatalogItem>& outItem) { }

	public Result CopyItemImageInfoByIndex(ref CopyItemImageInfoByIndexOptions options, out Nullable<KeyImageInfo>& outImageInfo) { }

	public Result CopyItemReleaseByIndex(ref CopyItemReleaseByIndexOptions options, out Nullable<CatalogRelease>& outRelease) { }

	public Result CopyLastRedeemedEntitlementByIndex(ref CopyLastRedeemedEntitlementByIndexOptions options, out Utf8String outRedeemedEntitlementId) { }

	public Result CopyLastRedeemEntitlementsResultByIndex(ref CopyLastRedeemEntitlementsResultByIndexOptions options, out Utf8String outEntitlementId) { }

	public Result CopyOfferById(ref CopyOfferByIdOptions options, out Nullable<CatalogOffer>& outOffer) { }

	public Result CopyOfferByIndex(ref CopyOfferByIndexOptions options, out Nullable<CatalogOffer>& outOffer) { }

	public Result CopyOfferImageInfoByIndex(ref CopyOfferImageInfoByIndexOptions options, out Nullable<KeyImageInfo>& outImageInfo) { }

	public Result CopyOfferItemByIndex(ref CopyOfferItemByIndexOptions options, out Nullable<CatalogItem>& outItem) { }

	public Result CopyTransactionById(ref CopyTransactionByIdOptions options, out Transaction outTransaction) { }

	public Result CopyTransactionByIndex(ref CopyTransactionByIndexOptions options, out Transaction outTransaction) { }

	public uint GetEntitlementsByNameCount(ref GetEntitlementsByNameCountOptions options) { }

	public uint GetEntitlementsCount(ref GetEntitlementsCountOptions options) { }

	public uint GetItemImageInfoCount(ref GetItemImageInfoCountOptions options) { }

	public uint GetItemReleaseCount(ref GetItemReleaseCountOptions options) { }

	public uint GetLastRedeemedEntitlementsCount(ref GetLastRedeemedEntitlementsCountOptions options) { }

	public uint GetLastRedeemEntitlementsResultCount(ref GetLastRedeemEntitlementsResultCountOptions options) { }

	public uint GetOfferCount(ref GetOfferCountOptions options) { }

	public uint GetOfferImageInfoCount(ref GetOfferImageInfoCountOptions options) { }

	public uint GetOfferItemCount(ref GetOfferItemCountOptions options) { }

	public uint GetTransactionCount(ref GetTransactionCountOptions options) { }

	public void QueryEntitlements(ref QueryEntitlementsOptions options, object clientData, OnQueryEntitlementsCallback completionDelegate) { }

	public void QueryEntitlementToken(ref QueryEntitlementTokenOptions options, object clientData, OnQueryEntitlementTokenCallback completionDelegate) { }

	public void QueryOffers(ref QueryOffersOptions options, object clientData, OnQueryOffersCallback completionDelegate) { }

	public void QueryOwnership(ref QueryOwnershipOptions options, object clientData, OnQueryOwnershipCallback completionDelegate) { }

	public void QueryOwnershipBySandboxIds(ref QueryOwnershipBySandboxIdsOptions options, object clientData, OnQueryOwnershipBySandboxIdsCallback completionDelegate) { }

	public void QueryOwnershipToken(ref QueryOwnershipTokenOptions options, object clientData, OnQueryOwnershipTokenCallback completionDelegate) { }

	public void RedeemEntitlements(ref RedeemEntitlementsOptions options, object clientData, OnRedeemEntitlementsCallback completionDelegate) { }

}

