namespace Game.Battle;

public class GrassUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<InstancesPerPrototype> <>9__21_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <IsGrassDataValid>b__21_0(InstancesPerPrototype x) { }

	}

	private readonly GrassRenderer _grassRenderer; //Field offset: 0x10
	private readonly GrassConfig _grassConfig; //Field offset: 0x18
	private readonly SkyController _skyController; //Field offset: 0x20
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x28
	private readonly PrototypesSettingsViewDescriptions _prototypesSettingsViewDescriptions; //Field offset: 0x30
	private readonly SettlementModel _settlementModel; //Field offset: 0x38
	private readonly LocationPlotSpotsModel _locationPlotSpotsModel; //Field offset: 0x40
	private readonly LocationPlotsViewsModel _locationPlotsViewsModel; //Field offset: 0x48
	private readonly bool _tryUseRendererIndirect; //Field offset: 0x50
	private readonly bool _hasDynamicCullingRects; //Field offset: 0x51
	private readonly InBattleSettingsModel _inBattleSettingsModel; //Field offset: 0x58
	private readonly List<OrientedBoundingRect> _dynamicCullingRects; //Field offset: 0x60
	private bool _isInitialized; //Field offset: 0x68
	private bool _needDisable; //Field offset: 0x69
	private bool _canUseGrass; //Field offset: 0x6A

	public GrassUpdater(GrassRenderer grassRenderer, GrassConfig grassConfig, SkyController skyController, ScopesLoadingModel scopesLoadingModel, InBattleSettingsModel inBattleSettingsModel, PrototypesSettingsViewDescriptions prototypesSettingsViewDescriptions, SettlementModel settlementModel, LocationPlotSpotsModel locationPlotSpotsModel, LocationDescription locationDescription, LocationPlotsViewsModel locationPlotsViewsModel, bool tryUseRendererIndirect, IRegisterDisposable registerDisposable) { }

	private void AddObbs(Vector3 position, Quaternion orientation, List<OrientedBoundingBoxData> obbDatas) { }

	private void Disable() { }

	private bool IsGrassDataValid() { }

	private bool IsSettingsValid() { }

	private void Load() { }

	private void Unload() { }

	public override void Update() { }

	private void UpdateGrass() { }

	private void UpdatePlotsGrassCulling() { }

}

