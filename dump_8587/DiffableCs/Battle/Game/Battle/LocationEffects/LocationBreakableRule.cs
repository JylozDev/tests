namespace Game.Battle.LocationEffects;

public static class LocationBreakableRule
{

	public static IDisposableContent<CompositeBreakableAnimationView> CreateAnimation(in LocationBreakableHit hitData, Transform viewTransform, MeshRenderer[] viewRenderers, IComponentInstantiateContent<CompositeBreakableAnimationView> animationPool, BreakableColliderHitTypeViewDescription hitTypeViewDescription) { }

	public static IDisposableContent<CompositeBreakableAnimationView> CreatePostAnimation(Transform viewTransform, MeshRenderer[] viewRenderers, IComponentInstantiateContent<CompositeBreakableAnimationView> postAnimationPool, BreakableColliderHitTypeViewDescription hitTypeViewDescription) { }

	private static void InitAnimation(in LocationBreakableHit hitData, Transform viewTransform, MeshRenderer[] viewRenderers, CompositeBreakableAnimationView animationBaseView, BreakableColliderHitTypeViewDescription hitTypeViewDescription) { }

	private static void InitPostAnimation(Transform viewTransform, MeshRenderer[] viewRenderers, CompositeBreakableAnimationView animationBaseViewFrame, BreakableColliderHitTypeViewDescription hitTypeViewDescription) { }

}

