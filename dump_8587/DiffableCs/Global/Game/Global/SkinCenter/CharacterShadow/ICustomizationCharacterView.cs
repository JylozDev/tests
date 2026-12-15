namespace Game.Global.SkinCenter.CharacterShadow;

public interface ICustomizationCharacterView
{

	public void SetRendererActiveStates(bool isActive, bool isLight) { }

	public void UpdateShadows(ShadowCastingMode shadowCastingMode) { }

}

