using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;


public class EventTrap : MonoBehaviour
{
    public static EventTrap Instance { get; private set; }

    [Header("Event Settings")]
    public int requiredPresses = 5;
    public float damagePerSecond = 1f;
    public float damageDelay = 3f;
    public float currentDelayTimer = 0f;

    private int currentPresses = 0;
    private bool isTrapped = false;

    private Coroutine trapCoroutine;
    private GhostTrap currentTrap;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }


    void Update()
    {
        if (!isTrapped) return;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            currentPresses++;

            if (currentPresses >= requiredPresses)
            {
                EndEvent();
            }
        }

    }


    public void StartEvent(GhostTrap trap)
    {
        currentTrap = trap; 
        isTrapped = true;
        currentPresses = 0;

        print("Ghost catch u");

        // 3. สั่งรัน Coroutine
        if (trapCoroutine != null) StopCoroutine(trapCoroutine);
        trapCoroutine = StartCoroutine(DamageSequence());
    }

    private void EndEvent()
    {
        isTrapped = false;

        if (trapCoroutine != null)
        {
            StopCoroutine(trapCoroutine);
            trapCoroutine = null;
        }

        if (currentTrap != null)
        {
            currentTrap.PlayerEscaped();
        }

    }

    private IEnumerator DamageSequence()
    {
        yield return new WaitForSeconds(damageDelay);

        while (isTrapped)
        {
            // Apply damage here
            yield return null;
        }
    }


}
