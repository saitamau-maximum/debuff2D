using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum DebuffType
{
    slow,
    jump,
    jumpCount,
    fallAccelaration,
    DebuffTypeCount,    // デバフ種類数
    all                 // デバフすべてを適用する
}

[System.Serializable]
public class DebuffStacks
{
    public int slow = 0;
    public int jump = 0;
    public int jumpCount = 2;
    public int fallAccelaration = 0;

    public static DebuffStacks operator +(DebuffStacks a, DebuffStacks b)
    {
        return new DebuffStacks
        {
            slow = a.slow + b.slow,
            jump = a.jump + b.jump,
            jumpCount = a.jumpCount + b.jumpCount,
            fallAccelaration = a.fallAccelaration + b.fallAccelaration
        };
    }
}

public class DebuffSystem : MonoBehaviour
{
    [Header("Floor Debuff Calculate Mode Settings")]
    [SerializeField] private bool useAutoGenerate = true;

    [Header("Manual Debuff Settings")]
    [SerializeField] private DebuffStacks manualStacks;

    [Header("Debuff References")]
    [SerializeField] private GameObject player;

    private SlowDebuff slowDebuff;
    private JumpDebuff jumpDebuff;
    private LimmitJump limmitJump;
    private FallAccelarate fallDebuff;
    private PlayerStatus status;

    private int currentFloor;

    private class TemporaryDebuff
    {
        public DebuffType type;
        public int value;
        public Coroutine coroutine;
    }

    private readonly List<TemporaryDebuff>
        activeTemporaryDebuffs = new();

    private void Start()
    {
        slowDebuff = player.GetComponent<SlowDebuff>();
        jumpDebuff = player.GetComponent<JumpDebuff>();
        limmitJump = player.GetComponent<LimmitJump>();
        fallDebuff = player.GetComponent<FallAccelarate>();
        status = player.GetComponent<PlayerStatus>();

        currentFloor = ScreenManager.Instance.CurrentFloor;

        ApplyDebuffs();
    }

    public void ApplyDebuffs()
    {
        status.ResetToBaseValues();

        DebuffStacks baseStacks =
            useAutoGenerate
            ? GenerateStacks(currentFloor)
            : manualStacks;

        DebuffStacks finalStacks =
            baseStacks + CreateTemporaryStacks();

        if (slowDebuff != null)
        {
            slowDebuff.Apply(finalStacks.slow);
            slowDebuff.ChangeStatus();
        }

        if (jumpDebuff != null)
        {
            jumpDebuff.Apply(finalStacks.jump);
            jumpDebuff.ChangeStatus();
        }

        if (limmitJump != null)
        {
            limmitJump.Apply(Mathf.Max(0, finalStacks.jumpCount));
            limmitJump.ChangeStatus();
        }

        if (fallDebuff != null)
        {
            fallDebuff.Apply(finalStacks.fallAccelaration);
            fallDebuff.ChangeStatus();
        }
    }

    public void AddTemporaryDebuff(
        int value,
        DebuffType type,
        float duration)
    {
        if (type < DebuffType.slow || type > DebuffType.all ||
            type == DebuffType.DebuffTypeCount)
        {
            Debug.LogWarning(
                $"AddTemporaryDebuff: Unsupported debuff type {type}.");
            return;
        }

        TemporaryDebuff debuff = new TemporaryDebuff
        {
            type = type,
            value = value
        };

        activeTemporaryDebuffs.Add(debuff);
        debuff.coroutine =
            StartCoroutine(TemporaryDebuffCoroutine(debuff, duration));

        ApplyDebuffs();
    }

    private IEnumerator TemporaryDebuffCoroutine(
        TemporaryDebuff debuff,
        float duration)
    {
        yield return new WaitForSeconds(duration);

        activeTemporaryDebuffs.Remove(debuff);

        ApplyDebuffs();
    }

    public void ResetTemporaryDebuffs()
    {
        foreach (TemporaryDebuff debuff in activeTemporaryDebuffs)
        {
            StopCoroutine(debuff.coroutine);
        }

        activeTemporaryDebuffs.Clear();

        ApplyDebuffs();
    }

    private DebuffStacks CreateTemporaryStacks()
    {
        DebuffStacks stacks = new DebuffStacks { jumpCount = 0 };

        foreach (TemporaryDebuff debuff in activeTemporaryDebuffs)
        {
            switch (debuff.type)
            {
                case DebuffType.slow:
                    stacks.slow += debuff.value;
                    break;

                case DebuffType.jump:
                    stacks.jump += debuff.value;
                    break;

                case DebuffType.jumpCount:
                    stacks.jumpCount -= debuff.value;
                    break;

                case DebuffType.fallAccelaration:
                    stacks.fallAccelaration += debuff.value;
                    break;

                case DebuffType.all:
                    stacks.slow += debuff.value;
                    stacks.jump += debuff.value;
                    stacks.jumpCount -= debuff.value;
                    stacks.fallAccelaration += debuff.value;
                    break;
            }
        }

        return stacks;
    }

    private DebuffStacks GenerateStacks(int floor)
    {
        DebuffStacks stacks = new DebuffStacks();

        stacks.slow = floor / 2;
        stacks.jump = (floor + 1) / 4;
        stacks.fallAccelaration = (floor + 1) / 4;

        stacks.jumpCount =
            (2 - (floor / 64)) > 0
            ? 2 - (floor / 64)
            : 0;

        return stacks;
    }
}