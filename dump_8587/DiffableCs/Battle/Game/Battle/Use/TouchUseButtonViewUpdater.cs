namespace Game.Battle.Use;

public class TouchUseButtonViewUpdater : IUpdater
{
	private readonly PreferredTargetModel _targetModel; //Field offset: 0x10
	private readonly UseView _useView; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private bool _isShowUseButton; //Field offset: 0x28

	private bool NeedShowButton
	{
		private get { } //Length: 266
	}

	public TouchUseButtonViewUpdater(PreferredTargetModel targetModel, UseView useView, IBattleEntitiesModel battleEntitiesModel) { }

	private bool get_NeedShowButton() { }

	public override void Update() { }

}

