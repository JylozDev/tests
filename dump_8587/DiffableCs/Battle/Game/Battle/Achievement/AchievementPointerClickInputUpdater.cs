namespace Game.Battle.Achievement;

public class AchievementPointerClickInputUpdater : IUpdater
{
	private readonly PointerButtonView _button; //Field offset: 0x10
	private readonly Action<PointerButtonView> _onClick; //Field offset: 0x18

	public AchievementPointerClickInputUpdater(PointerButtonView button, Action<PointerButtonView> onClick) { }

	public override void Update() { }

}

