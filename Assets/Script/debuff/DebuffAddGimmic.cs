using System.Collections;
using UnityEngine;

public class DebuffAddGimmic : MonoBehaviour
{
    [SerializeField] private DebuffSystem debuffSystem;
    [SerializeField] private Collider2D playerCollider;
    [SerializeField] private int addValue;
    [SerializeField] private float deltaTime;
    [SerializeField] private DebuffType type;

    private Coroutine loopCoroutine;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other != playerCollider)
        {
            return;
        }

        if (loopCoroutine == null)
        {
            loopCoroutine =
                StartCoroutine(DebuffLoop());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other != playerCollider)
        {
            return;
        }

        StopLoop();
    }

    private void OnDisable()
    {
        StopLoop();
    }

    private void StopLoop()
    {
        if (loopCoroutine != null)
        {
            StopCoroutine(loopCoroutine);
            loopCoroutine = null;
        }
    }

    private IEnumerator DebuffLoop()
    {
        while (true)
        {
            debuffSystem.AddTemporaryDebuff(
                addValue,
                type,
                deltaTime);

            yield return new WaitForSeconds(deltaTime);
        }
    }
}