namespace Game.Global.Dithering;

public interface IDitheringView
{

	public void DisableDithering() { }

	public void EnableDitheringWithAlpha(float alpha) { }

	public void InvalidateAlpha() { }

}

