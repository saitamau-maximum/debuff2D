using UnityEngine;

public class DebuffIconUI : MonoBehaviour
{
    [SerializeField] private FloorDifficultySystem difficulty;
    [SerializeField] private GameObject slowIcon;
    [SerializeField] private GameObject reducedJumpPowerIcon;
    [SerializeField] private GameObject reducedJumpCountIcon;
    [SerializeField] private GameObject fasterFallingIcon;

    private void OnEnable()
    {
        difficulty.DebuffsChanged += Refresh;
        Refresh(difficulty.ActiveDebuffs);
    }

    private void OnDisable()
    {
        difficulty.DebuffsChanged -= Refresh;
    }

    private void Refresh(DebuffKind activeDebuffs)
    {
        slowIcon.SetActive((activeDebuffs & DebuffKind.Slow) != 0);
        reducedJumpPowerIcon.SetActive((activeDebuffs & DebuffKind.ReducedJumpPower) != 0);
        reducedJumpCountIcon.SetActive((activeDebuffs & DebuffKind.ReducedJumpCount) != 0);
        fasterFallingIcon.SetActive((activeDebuffs & DebuffKind.FasterFalling) != 0);
    }
}
