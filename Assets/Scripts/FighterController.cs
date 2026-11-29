using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public enum CombatMode
{
    Manual,
    Auto
}

[System.Serializable]
public class AttackData
{
    public string attackName;

    [Min(0)]
    public int animationIndex;

    [Min(0f)]
    public float damage = 10f;

    [Min(0.1f)]
    public float range = 1.2f;
}

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(FighterHealth))]
public class FighterController : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private AttackData[] attacks;

    [Header("Input Buffer")]
    [SerializeField, Range(1, 5)]
    private int maxBufferedAttacks = 2;

    [SerializeField, Min(0.01f)]
    private float attackBufferDuration = 0.75f;

    [SerializeField]
    private bool useScreenInput = true;

    [Header("Damage Settings")]
    [SerializeField, Min(0f)]
    private float attackPower = 1f;

    [SerializeField, Range(0f, 1f)]
    private float damageVariation = 0.25f;

    [SerializeField, Range(0f, 1f)]
    private float criticalChance = 0.15f;

    [SerializeField, Min(1f)]
    private float criticalMultiplier = 2f;

    [Header("Collision Settings")]
    [SerializeField, Min(0.1f)]
    private float minimumDistance = 1.2f;

    [SerializeField, Min(0f)]
    private float hitTolerance = 0.15f;

    [Header("Arena Bounds")]
    [SerializeField] private float minX = -2f;
    [SerializeField] private float maxX = 2f;

    [Header("Movement Settings")]
    [SerializeField] private Transform opponent;

    [SerializeField, Min(0.1f)]
    private float moveSpeed = 5f;

    [SerializeField, Min(0f)]
    private float rotationSpeed = 25f;

    [Header("Combat Settings")]
    [SerializeField]
    private CombatMode combatMode = CombatMode.Manual;

    [SerializeField, Min(0.1f)]
    private float attackInterval = 1f;

    [Header("Animator Settings")]
    [SerializeField]
    private string idleState = "Mma Idle";

    private Animator animator;
    private FighterHealth ownHealth;
    private FighterHealth enemyHealth;

    private AttackData currentAttack;

    private bool isAttacking;
    private bool damageDealt;

    private float timer;

    private float powerMultiplier = 1f;
    private float movementMultiplier = 1f;

    private int idleHash;

    private readonly Queue<float> bufferedAttacks = new();
    private readonly List<RaycastResult> uiHits = new();

    private static readonly int AttackHash =
        Animator.StringToHash("Attack");

    private static readonly int AttackIndexHash =
        Animator.StringToHash("AttackIndex");

    private static readonly int IsMovingHash =
        Animator.StringToHash("IsMoving");

    public bool IsAttacking => isAttacking;
    public CombatMode Mode => combatMode;

    public bool CanFight =>
        opponent != null &&
        opponent != transform &&
        ownHealth != null &&
        enemyHealth != null &&
        !ownHealth.IsDead &&
        !enemyHealth.IsDead;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        ownHealth = GetComponent<FighterHealth>();

        idleHash = Animator.StringToHash(idleState);

        animator.applyRootMotion = false;

        ResetAnimator();
    }

    private void Start()
    {
        CacheOpponent();
    }

    private void Update()
    {
        if (!CanFight)
        {
            if (isAttacking || bufferedAttacks.Count > 0)
                CancelAttack();

            return;
        }

        if (!isAttacking)
            FaceOpponent();

        switch (combatMode)
        {
            case CombatMode.Manual:
                UpdateManualMode();
                break;

            case CombatMode.Auto:
                UpdateAutoMode();
                break;
        }
    }

    // MARK: - Opponent

    public void SetOpponent(Transform newOpponent)
    {
        CancelAttack();

        opponent = newOpponent;

        CacheOpponent();
    }

    private void CacheOpponent()
    {
        enemyHealth = opponent != null
            ? opponent.GetComponent<FighterHealth>()
            : null;

        if (opponent == null || opponent == transform || enemyHealth == null)
            Debug.LogError($"{name}: Assign a different opponent with FighterHealth.", this);
    }

    // MARK: - Input

    private void UpdateManualMode()
    {
        if (useScreenInput)
        {
            bool tapped =
                Touchscreen.current?.primaryTouch.press
                    .wasPressedThisFrame == true;

            bool clicked =
                Mouse.current?.leftButton
                    .wasPressedThisFrame == true;

            Vector2 position = tapped
                ? Touchscreen.current.primaryTouch.position.ReadValue()
                : clicked ? Mouse.current.position.ReadValue() : Vector2.zero;

            if ((tapped || clicked) && !IsOverControl(position))
                ManualAttack();
        }

        RemoveExpiredInputs();

        if (bufferedAttacks.Count == 0)
            return;

        if (!CanStartAttack())
            return;

        bufferedAttacks.Dequeue();

        Attack();
    }

    public void ManualAttack()
    {
        if (combatMode != CombatMode.Manual || !CanFight)
            return;

        RemoveExpiredInputs();

        if (bufferedAttacks.Count >= Mathf.Max(1, maxBufferedAttacks))
            bufferedAttacks.Dequeue();

        bufferedAttacks.Enqueue(Time.time);
    }

    private bool IsOverControl(Vector2 position)
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData pointer = new PointerEventData(EventSystem.current) { position = position };
        uiHits.Clear();
        EventSystem.current.RaycastAll(pointer, uiHits);
        foreach (RaycastResult hit in uiHits)
        {
            if (hit.gameObject.GetComponentInParent<Selectable>() != null)
                return true;
        }
        return false;
    }

    private void RemoveExpiredInputs()
    {
        if (isAttacking)
            return;

        while (bufferedAttacks.Count > 0)
        {
            float age = Time.time - bufferedAttacks.Peek();

            if (age <= attackBufferDuration)
                break;

            bufferedAttacks.Dequeue();
        }
    }

    // MARK: - Auto Combat

    private void UpdateAutoMode()
    {
        if (isAttacking)
            return;

        timer += Time.deltaTime;

        if (timer >= attackInterval)
            Attack();
    }

    // MARK: - Attack

    private bool CanStartAttack()
    {
        return CanFight &&
               !isAttacking &&
               IsIdle() &&
               !animator.IsInTransition(0);
    }

    private void Attack()
    {
        if (!CanStartAttack())
            return;

        if (attacks == null || attacks.Length == 0)
        {
            Debug.LogWarning(
                $"{name}: No attacks configured.",
                this
            );

            timer = 0f;
            return;
        }

        AttackData attack =
            attacks[Random.Range(0, attacks.Length)];

        if (attack == null)
        {
            Debug.LogWarning($"{name}: Selected attack is not configured.", this);
            timer = 0f;
            return;
        }

        StartCoroutine(PerformAttack(attack));
    }

    private IEnumerator PerformAttack(AttackData attack)
    {
        isAttacking = true;
        damageDealt = false;

        currentAttack = attack;
        timer = 0f;

        float range = Mathf.Max(
            attack.range,
            minimumDistance
        );

        if (GetOpponentDistance() > range + 0.01f)
            yield return MoveToOpponent(range);

        if (!CanFight ||
            GetOpponentDistance() > range + hitTolerance)
        {
            FinishAttack();
            yield break;
        }

        // Wait until movement animation has finished.

        float timeout = 2f;

        while (CanFight &&
               (!IsIdle() || animator.IsInTransition(0)) &&
               timeout > 0f)
        {
            timeout -= Time.deltaTime;
            yield return null;
        }

        if (!CanFight ||
            !IsIdle() ||
            animator.IsInTransition(0) ||
            GetOpponentDistance() > range + hitTolerance)
        {
            if (CanFight && timeout <= 0f)
                Debug.LogWarning($"{name}: Animator did not return to idle.", this);
            FinishAttack();
            yield break;
        }

        FaceOpponent(true);

        animator.ResetTrigger(AttackHash);

        animator.SetInteger(
            AttackIndexHash,
            attack.animationIndex
        );

        animator.SetTrigger(AttackHash);

        // Wait for attack animation to start.

        timeout = 2f;

        while (CanFight && IsIdle() && timeout > 0f)
        {
            timeout -= Time.deltaTime;
            yield return null;
        }

        if (!CanFight || IsIdle())
        {
            if (CanFight)
                Debug.LogWarning($"{name}: Attack animation did not start. Check AttackIndex and animator transitions.", this);
            FinishAttack();
            yield break;
        }

        // Wait for attack animation to finish.

        timeout = 10f;

        while (CanFight &&
               (!IsIdle() || animator.IsInTransition(0)) &&
               timeout > 0f)
        {
            timeout -= Time.deltaTime;
            yield return null;
        }

        if (CanFight && timeout <= 0f)
            Debug.LogWarning($"{name}: Attack animation did not finish.", this);

        FinishAttack();
    }

    // MARK: - Damage

    public void DealDamage()
    {
        if (!CanFight ||
            !isAttacking ||
            damageDealt ||
            currentAttack == null)
            return;

        damageDealt = true;

        float range = Mathf.Max(
            currentAttack.range,
            minimumDistance
        );

        if (GetOpponentDistance() > range + hitTolerance)
        {
            Debug.Log($"{name}: Attack missed.");
            return;
        }

        float variation = Random.Range(
            1f - damageVariation,
            1f + damageVariation
        );

        float damage =
            currentAttack.damage *
            attackPower *
            powerMultiplier *
            variation;

        bool isCritical = Random.value < criticalChance;

        if (isCritical)
            damage *= criticalMultiplier;

        damage = Mathf.Max(0f, Mathf.Round(damage));

        enemyHealth.TakeDamage(damage);

        Debug.Log(
            $"{name} | {currentAttack.attackName} | " +
            $"{damage} DMG | Critical: {isCritical}"
        );
    }

    // MARK: - Movement

    private IEnumerator MoveToOpponent(float range)
    {
        float timeout = 5f;

        while (CanFight && timeout > 0f)
        {
            Vector3 direction =
                opponent.position - transform.position;

            direction.y = 0f;

            float distance = direction.magnitude;

            if (distance <= range + 0.01f)
                break;

            animator.SetBool(IsMovingHash, true);

            FaceOpponent();

            Vector3 targetPosition =
                opponent.position -
                direction.normalized * range;

            targetPosition.y = transform.position.y;

            Vector3 nextPosition = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed *
                movementMultiplier *
                Time.deltaTime
            );

            nextPosition.x = Mathf.Clamp(
                nextPosition.x,
                minX,
                maxX
            );

            transform.position = nextPosition;

            timeout -= Time.deltaTime;

            yield return null;
        }

        animator.SetBool(IsMovingHash, false);
    }

    private float GetOpponentDistance()
    {
        if (opponent == null)
            return float.PositiveInfinity;

        Vector3 direction =
            opponent.position - transform.position;

        direction.y = 0f;

        return direction.magnitude;
    }

    private void FaceOpponent(bool instant = false)
    {
        if (opponent == null)
            return;

        Vector3 direction =
            opponent.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = instant
            ? targetRotation
            : Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
    }

    // MARK: - Combat Modifiers

    public void SetCombatModifiers(
        float power,
        float animationSpeed,
        float movementSpeed
    )
    {
        powerMultiplier = Mathf.Max(0f, power);

        movementMultiplier = Mathf.Max(
            0.1f,
            movementSpeed
        );

        animator.speed = Mathf.Max(
            0.1f,
            animationSpeed
        );
    }

    public void ResetCombatModifiers()
    {
        SetCombatModifiers(1f, 1f, 1f);
    }

    // MARK: - Combat Mode

    public void SetAutoMode()
    {
        combatMode = CombatMode.Auto;

        bufferedAttacks.Clear();
        timer = 0f;
    }

    public void SetManualMode()
    {
        combatMode = CombatMode.Manual;

        bufferedAttacks.Clear();
        timer = 0f;
    }

    // MARK: - Animator

    private bool IsIdle()
    {
        return animator
            .GetCurrentAnimatorStateInfo(0)
            .shortNameHash == idleHash;
    }

    private void ResetAnimator()
    {
        if (animator == null)
            return;

        animator.SetBool(IsMovingHash, false);
        animator.ResetTrigger(AttackHash);
    }

    private void FinishAttack()
    {
        ResetAnimator();

        currentAttack = null;

        isAttacking = false;
        damageDealt = false;

        timer = 0f;

        // Inputs entered during an attack get a fresh buffer window at recovery.
        int count = bufferedAttacks.Count;
        for (int i = 0; i < count; i++)
        {
            bufferedAttacks.Dequeue();
            bufferedAttacks.Enqueue(Time.time);
        }
    }

    public void CancelAttack()
    {
        StopAllCoroutines();

        bufferedAttacks.Clear();

        FinishAttack();
    }

    public void ResetForRound()
    {
        CancelAttack();

        CacheOpponent();

        animator.Rebind();
        animator.Update(0f);

        ResetAnimator();

        FaceOpponent(true);
    }

    private void OnDisable()
    {
        CancelAttack();
    }
}