using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class FreezeEnemies : MonoBehaviour
{
    [Header("Freeze Settings")]
    public int maxFreezeUses = 5;
    public int freezeCost = 10;
    public float freezeDuration = 3f;

    [Header("Player Money")]
    public PlayerMoney playerMoney;

    [Header("Freeze Icons")]
    public GameObject[] freezeIcons;

    private int remainingUses;
    private bool isFreezing;

    private readonly List<PausedEnemy> pausedEnemies = new();

    private class PausedEnemy
    {
        public EnemyChase movement;
        public Rigidbody2D body;
        public RigidbodyConstraints2D originalConstraints;
    }

    private void Start()
    {
        remainingUses = maxFreezeUses;

        if (playerMoney == null)
        {
            playerMoney = GetComponent<PlayerMoney>();
        }

        if (playerMoney == null)
        {
            playerMoney = FindFirstObjectByType<PlayerMoney>();
        }

        UpdateFreezeIcons();
    }

    private void Update()
    {
        if (Keyboard.current == null || Time.timeScale == 0f)
            return;

        if (Keyboard.current.fKey.wasPressedThisFrame && !isFreezing)
        {
            TryFreeze();
        }
    }

    private void TryFreeze()
    {
        if (remainingUses <= 0)
        {
            Debug.Log("No freeze uses remaining!");
            return;
        }

        if (playerMoney == null)
        {
            Debug.LogWarning("Player Money is not assigned!");
            return;
        }

        if (!playerMoney.CanAfford(freezeCost))
        {
            Debug.Log("You need 10 coins to freeze enemies!");
            return;
        }

        if (!playerMoney.SpendMoney(freezeCost))
            return;

        remainingUses--;

        UpdateFreezeIcons();

        StartCoroutine(PauseEnemies());
    }

    private void UpdateFreezeIcons()
    {
        if (freezeIcons == null)
            return;

        for (int i = 0; i < freezeIcons.Length; i++)
        {
            if (freezeIcons[i] == null)
                continue;

            Image iceImage = freezeIcons[i].GetComponent<Image>();

            if (iceImage != null)
            {
                iceImage.enabled = i < remainingUses;
            }
            else
            {
                Debug.LogWarning(
                    "Image component missing on " +
                    freezeIcons[i].name
                );
            }
        }

        Debug.Log("Freeze uses remaining: " + remainingUses);
    }

    private IEnumerator PauseEnemies()
    {
        isFreezing = true;

        float finishTime =
            Time.realtimeSinceStartup + freezeDuration;

        while (Time.realtimeSinceStartup < finishTime)
        {
            EnemyChase[] enemies =
                FindObjectsByType<EnemyChase>(
                    FindObjectsSortMode.None
                );

            foreach (EnemyChase enemy in enemies)
            {
                if (!enemy.enabled || IsAlreadyPaused(enemy))
                    continue;

                PausedEnemy saved = new PausedEnemy
                {
                    movement = enemy,
                    body = enemy.GetComponent<Rigidbody2D>()
                };

                if (saved.body != null)
                {
                    saved.originalConstraints =
                        saved.body.constraints;

                    saved.body.linearVelocity = Vector2.zero;
                    saved.body.angularVelocity = 0f;

                    saved.body.constraints =
                        RigidbodyConstraints2D.FreezeAll;
                }

                pausedEnemies.Add(saved);

                enemy.enabled = false;
            }

            yield return null;
        }

        ResumeEnemies();
    }

    private bool IsAlreadyPaused(EnemyChase enemy)
    {
        foreach (PausedEnemy saved in pausedEnemies)
        {
            if (saved.movement == enemy)
                return true;
        }

        return false;
    }

    private void ResumeEnemies()
    {
        foreach (PausedEnemy saved in pausedEnemies)
        {
            if (saved.body != null)
            {
                saved.body.constraints =
                    saved.originalConstraints;
            }

            if (saved.movement != null)
            {
                saved.movement.enabled = true;
            }
        }

        pausedEnemies.Clear();

        isFreezing = false;
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        ResumeEnemies();
    }
}