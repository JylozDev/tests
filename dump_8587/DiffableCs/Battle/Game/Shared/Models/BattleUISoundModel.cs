namespace Game.Shared.Models;

public class BattleUISoundModel
{
	private readonly Dictionary<BattleUISoundType, Event> _sounds; //Field offset: 0x10
	private readonly Dictionary<BattleUISoundType, Event> _activeSounds; //Field offset: 0x18

	public ValueCollection<BattleUISoundType, Event> Sounds
	{
		 get { } //Length: 68
	}

	public BattleUISoundModel() { }

	public void Clear() { }

	public ValueCollection<BattleUISoundType, Event> get_Sounds() { }

	public void PlaySound(BattleUISoundType uiSoundType) { }

	public void SetSound(BattleUISoundType uiSoundType, Event soundEvent) { }

}

