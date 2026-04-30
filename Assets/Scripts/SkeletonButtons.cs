using UnityEngine;

public class SkeletonButtons : MonoBehaviour
{
    public void TauntButton()
    {
        if (SkeletonController.Instance != null)
            SkeletonController.Instance.PlayTaunt();
    }

    public void AttackButton()
    {
        if (SkeletonController.Instance != null)
            SkeletonController.Instance.PlayAttack();
    }
}