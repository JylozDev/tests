namespace Game.Global.SkinCenter.UI.ModelUpdaters.ShopPacks;

public class SkinCenterShopPacksTimerModelUpdater : IUpdater
{
	private readonly SkinCenterShopPacksModel _skinCenterShopPacksModel; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private long _nearestEndTs; //Field offset: 0x20
	private bool _hasLoadedData; //Field offset: 0x28

	public SkinCenterShopPacksTimerModelUpdater(SkinCenterShopPacksModel skinCenterShopPacksModel, INow now) { }

	private long GetNearestEndTs() { }

	public override void Update() { }

}

