namespace Game.Battle.Entities.Plot.LocationPlot.Unlock;

public class PlotUnlockBuilderTargetProvider : TargetProvider
{
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x28
	private readonly PlotUnlockBuilderTargetActions _targetActions; //Field offset: 0x30
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x38

	public PlotUnlockBuilderTargetProvider(BattleModel battleModel, PlotUnlockBuilderTargetActions targetActions, LocalizationKeys localizationKeys) { }

	protected virtual ITargetAction GetTargetAction() { }

}

