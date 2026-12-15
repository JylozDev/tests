namespace Game.LoadingScreen;

public class LoadingScreenTipUpdater : IUpdater
{
	private readonly LoadingTipPanelView _loadingTipPanelView; //Field offset: 0x10
	private readonly LoadingScreenTipDescriptions _tipDescriptions; //Field offset: 0x18
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYears; //Field offset: 0x20
	private float _updateTime; //Field offset: 0x28
	private int _cachedImprisonment; //Field offset: 0x2C
	private List<TipDescription> _cachedTips; //Field offset: 0x30

	public LoadingScreenTipUpdater(LoadingTipPanelView loadingTipPanelView, LoadingScreenTipDescriptions tipDescriptions, IImprisonmentYearsReadonlyModel imprisonmentYears) { }

	private Text GetRandomTip() { }

	public override void Update() { }

}

