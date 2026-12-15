namespace Game.Battle.Entities.Grenade.Models;

public class GrenadeDrawTsModel
{
	public long DrawTs; //Field offset: 0x10
	public bool ShouldBeDrawn; //Field offset: 0x18
	public long PrevSimulatedTickIndex; //Field offset: 0x20
	public long NextSimulatedTickIndex; //Field offset: 0x28

	public GrenadeDrawTsModel() { }

}

