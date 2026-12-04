using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class FreezeEnemies : MonoBehaviour
{
    public float freezeDuration = 3f;

    private bool isFreezing = false;

    private readonly List<FrozenEnemy> frozenEnemies = new();

    private class FrozenEnemy
    {
        public EnemyChase movement;
        public Rigidbody2D body;
        public RigidbodyConstraints2D originalConstraints;
    }

    private void Update()
    {
        if (Keyboard.current == null || Time.timeScale == 0f)
            return;

        if (Keyboard.current.fKey.wasPressedThisFrame && !isFreezing)
        {
            StartCoroutine(FreezeAllEnemies());
        }
    }

    private IEnumerator FreezeAllEnemies()
    {
        isFreezing = true;

        float endTime = Time.time + freezeDuration;

        while (Time.time < endTime)
        {
            EnemyChase[] enemies = FindObjectsByType<EnemyChase>(
                FindObjectsSortMode.None
            );

            foreach (EnemyChase enemy in enemies)
            {
                if (enemy == null || !enemy.enabled)
                    continue;

                FrozenEnemy frozen = new FrozenEnemy
                {
                    movement = enemy,
                    body = enemy.GetComponent<Rigidbody2D>()
                };

                if (frozen.body != null)
                {
                    frozen.originalConstraints =
                        frozen.body.constraints;

                    frozen.body.linearVelocity = Vector2.zero;
                    frozen.body.angularVelocity = 0f;

                    frozen.body.constraints =
                        RigidbodyConstraints2D.FreezeAll;
                }

                enemy.enabled = false;

                frozenEnemies.Add(frozen);
            }

            yield return null;
        }

        ResumeEnemies();
    }

    private void ResumeEnemies()
    {
        foreach (FrozenEnemy enemy in frozenEnemies)
        {
            if (enemy.body != null)
            {
                enemy.body.constraints =
                    enemy.originalConstraints;
            }

            if (enemy.movement != null)
            {
                enemy.movement.enabled = true;
            }
        }

        frozenEnemies.Clear();

        isFreezing = false;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        ResumeEnemies();
    }
}