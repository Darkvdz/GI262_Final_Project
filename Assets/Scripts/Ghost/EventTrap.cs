using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;


public class EventTrap : MonoBehaviour
{
    public static EventTrap Instance { get; private set; }

    [Header("Event Settings")]
    public int requiredPresses = 5;
    public float damageDelay = 3f;

    [Header("Spacebar UI Animation")]
    public GameObject spacebarUI;
    public Animator spacebarAnim;
    public float pressAnimDuration = 0.12f;
    public float brokeDisplayDuration = 0.5f;

    [Header("Camera Shake")]
    public float shakeLevel = 0.15f;

    private int currentPresses = 0;
    private bool isTrapped = false;
    private float pressVisualTimer = 0f;

    private Coroutine trapCoroutine;
    private Coroutine hideUICoroutine;
    private GhostTrap currentTrap;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (spacebarUI != null)
        {
            if (spacebarAnim == null) spacebarAnim = spacebarUI.GetComponent<Animator>();
            spacebarUI.SetActive(false);
        }
    }


    void Update()
    {
        if (!isTrapped) return;

        if (pressVisualTimer > 0f)
        {
            pressVisualTimer -= Time.deltaTime;
        }

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            currentPresses++;
            pressVisualTimer = pressAnimDuration;

            if (CameraFollow.instance != null)
            {
                CameraFollow.instance.Shake(pressAnimDuration, shakeLevel);
            }

            if (currentPresses >= requiredPresses)
            {
                EndEvent();
                return;
            }
        }

        if (spacebarAnim != null)
        {
            bool showPressed = (Keyboard.current != null && Keyboard.current.spaceKey.isPressed) || pressVisualTimer > 0f;
            spacebarAnim.SetBool("isPressed", showPressed);
        }

    }

    #region StartEvent
    public void StartEvent(GhostTrap trap)
    {
        currentTrap = trap;
        isTrapped = true;
        currentPresses = 0;
        pressVisualTimer = 0f;

        print("Ghost catch u");

        if (hideUICoroutine != null)
        {
            StopCoroutine(hideUICoroutine);
            hideUICoroutine = null;
        }

        if (spacebarUI != null)
        {
            spacebarUI.SetActive(true);
        }

        if (spacebarAnim != null)
        {
            spacebarAnim.SetBool("isPressed", false);
            spacebarAnim.SetBool("isBroke", false);
        }

        if (trapCoroutine != null) StopCoroutine(trapCoroutine);
        trapCoroutine = StartCoroutine(DamageSequence());
    }

    #endregion


    #region EndEvent
    private void EndEvent()
    {
        isTrapped = false;

        if (trapCoroutine != null)
        {
            StopCoroutine(trapCoroutine);
            trapCoroutine = null;
        }

        if (hideUICoroutine != null) StopCoroutine(hideUICoroutine);
        hideUICoroutine = StartCoroutine(BreakSequence());
    }

    #endregion

    #region DMG 
    private IEnumerator DamageSequence()
    {
        yield return new WaitForSeconds(damageDelay);

        while (isTrapped)
        {
            if (Player.Instance != null && currentTrap != null)
            {
                Player.Instance.TakeDamage(currentTrap.attackDamage);
            }

            yield return new WaitForSeconds(1f);
        }
    }

    #endregion

    #region spacebarUI
    private IEnumerator BreakSequence()
    {
        if (spacebarAnim != null)
        {
            spacebarAnim.SetBool("isPressed", true);
        }

        yield return new WaitForSeconds(pressAnimDuration);

        if (spacebarAnim != null)
        {
            spacebarAnim.SetBool("isBroke", true);
        }

        if (currentTrap != null)
        {
            currentTrap.PlayerEscaped();
        }

        yield return new WaitForSeconds(brokeDisplayDuration);

        if (!isTrapped && spacebarUI != null)
        {
            if (spacebarAnim != null) spacebarAnim.SetBool("isPressed", false);
            spacebarUI.SetActive(false);
        }

        hideUICoroutine = null;
    }
    #endregion

}
