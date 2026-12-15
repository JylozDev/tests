namespace Game.Battle.LocationEffects;

public class LocationCoastlinesEmittersUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public LocationCoastlinesEmittersUpdater <>4__this; //Field offset: 0x10
		public LocationViewDescriptions locationViewDescriptions; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly List<CoastlineView> _coastlineViews; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly LocationViewDescriptions _locationViewDescriptions; //Field offset: 0x20
	private bool _wasInit; //Field offset: 0x28

	public LocationCoastlinesEmittersUpdater(List<CoastlineView> coastlineViews, IBattleEntitiesModel battleEntitiesModel, LocationViewDescriptions locationViewDescriptions, IRegisterDisposable registerDisposable) { }

	private void InitCoastlineSound(LocationViewDescriptions locationViewDescriptions) { }

	public override void Update() { }

}

