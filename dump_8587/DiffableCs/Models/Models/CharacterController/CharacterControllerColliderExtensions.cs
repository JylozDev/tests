namespace Models.CharacterController;

public static class CharacterControllerColliderExtensions
{

	private static ValueTuple<Single, Single, Single> CalculateCapsuleColliderByCharacterParams(float characterLength, float characterRadius, float characterStepHeight) { }

	public static ValueTuple<Single, Single, Single> CalculateDefaultCapsuleColliderByState(PhysicsCharacterConfig physicsCharacterConfig, CrouchModel crouch, KnockoutModel knockout) { }

	public static ValueTuple<Single, Single, Single> CalculateDefaultCapsuleColliderByState(PhysicsCharacterConfig physicsCharacterConfig, bool isCrouching) { }

	public static bool IsCrouching(CrouchModel crouch, KnockoutModel knockout) { }

	public static ValueTuple<Single, Single> RecalculateCapsuleColliderForAnotherRadius(float oldCapsuleLength, float oldCapsuleRadius, float newCapsuleRadius) { }

}

