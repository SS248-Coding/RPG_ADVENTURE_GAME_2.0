using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.U2D.Animation;

public class PlayerMovement : MonoBehaviour
{
    private bool playingFootsteps = false;
    public float footstepSpeed = 0.5f;
    public float speed = 5f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 movement;
    private bool isAttacking = false;
    private float attackTimer = 0f;
    private Vector2 lastMoveDir = Vector2.down;
    private Coroutine normalAttackRoutine;
    private Coroutine specialAttackRoutine;
    private Animator animator;
    private bool isSpecialAttacking = false;

    [SerializeField] private float specialAttackDuration = 0.35f;
    [SerializeField] private float normalAttackDuration = 0.35f;

    private Camera mainCam;
    public GameObject sp;

    public GameObject attackItem;
    private SpriteLibraryAsset spriteAssetLibrary;

    public string specialAttackName;
    [SerializeField] private AttackHitboxPrefab[] specialHitboxPrefabs;

    [SerializeField] private string[] jabAttackNames;
    [SerializeField] private string[] shootAttackNames;
    public string normalAttackName = "SwordSlash";
    [SerializeField] public Dictionary<string, SpriteLibraryAsset> spas;

    
    [SerializeField] private AttackHitboxPrefab[] normalHitboxPrefabs;
    private int slashFlip = 1;

    void Start()
    {
        spriteAssetLibrary = attackItem.GetComponent<SpriteLibrary>().spriteLibraryAsset;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        mainCam = Camera.main;
    }

    void Update()
    {
        if (PauseController.isGamePaused)
        {
            if (rb != null)
                rb.linearVelocity = Vector2.zero;
            if (animator != null)
                animator.SetBool("isWalking", false);
            StopFootsteps();
            return;
        }

        if (isSpecialAttacking || isAttacking)
        {
            attackTimer += Time.deltaTime;
            if (rb != null)
                rb.linearVelocity = Vector2.zero;
            if (animator != null)
                animator.SetBool("isWalking", false);
            StopFootsteps();
            return;
        }

        bool isMoving = movement.sqrMagnitude > 0.0001f;

        if (animator != null)
        {
            animator.SetBool("isWalking", isMoving);
        }

        if (isMoving && !playingFootsteps)
        {
            StartFootsteps();
        }
        else if (!isMoving && playingFootsteps)
        {
            StopFootsteps();
        }
    }

    void FixedUpdate()
    {
        if (animator != null)
            animator.SetBool("isAttacking", isAttacking);

        if (rb == null) return;

        if (PauseController.isGamePaused || isSpecialAttacking || isAttacking)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = movement * speed;
    }

    void StartFootsteps()
    {
        playingFootsteps = true;
        InvokeRepeating(nameof(PlayFootsteps), 0f, footstepSpeed);
    }

    void StopFootsteps()
    {
        playingFootsteps = false;
        CancelInvoke(nameof(PlayFootsteps));
    }

    void PlayFootsteps()
    {
        SoundEffectManager.Play("Footstep");
    }

    public void Move(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();

        if (input.sqrMagnitude > 0.0001f)
        {
            lastMoveDir = input.normalized;
        }

        if (context.canceled)
        {
            movement = Vector2.zero;
            if (animator != null)
            {
                animator.SetBool("isWalking", false);
                animator.SetFloat("LastInputX", lastMoveDir.x);
                animator.SetFloat("LastInputY", lastMoveDir.y);
            }
        }
        else
        {
            movement = input;
        }

        if (animator != null)
        {
            animator.SetFloat("InputX", movement.x);
            animator.SetFloat("InputY", movement.y);
        }
    }

    public void SpecialAttack(InputAction.CallbackContext context)
    {
        if (!context.performed || PauseController.isGamePaused || isSpecialAttacking || isAttacking || animator == null)
            return;

        int stateHash = Animator.StringToHash(specialAttackName);
        if (!animator.HasState(0, stateHash))
        {
            Debug.LogWarning("Animator missing state 'SpecialAttack' on layer 0.");
            return;
        }

        if (sp != null && mainCam != null && Mouse.current != null)
        {
            Vector2 screenPos = Mouse.current.position.ReadValue();
            Vector3 worldPos = mainCam.ScreenToWorldPoint(
                new Vector3(screenPos.x, screenPos.y, -mainCam.transform.position.z)
            );
            worldPos.z = sp.transform.position.z;
            // sp.transform.position = worldPos;
        }

        isSpecialAttacking = true;
        attackTimer = 0f;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;
        StopFootsteps();

        RestoreSpriteRenderer();

        AttackHitboxPrefab specialPrefab = FindPrefabByName(specialHitboxPrefabs, specialAttackName);
        if (specialPrefab != null)
        {
            Instantiate(specialPrefab, transform.position, Quaternion.identity);
        }

        animator.SetBool("isWalking", false);
        //animator.SetBool("isSpecialAttacking", true);
        animator.SetFloat("LastInputX", lastMoveDir.x);
        animator.SetFloat("LastInputY", lastMoveDir.y);
        animator.Play(stateHash, 0, 0f);

        if (specialAttackRoutine != null)
            StopCoroutine(specialAttackRoutine);

        specialAttackRoutine = StartCoroutine(ResetAfterSpecialAttack(stateHash));
    }

    public bool JabOrSlash(string[] l)
    {
        if (l.Contains(normalAttackName)) 
        {
            return true;
        } else {
            return false;
        }
    }

    public void TriggerAttack()
    {
        if (PauseController.isGamePaused || isSpecialAttacking || isAttacking || animator == null)
            return;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;
        StopFootsteps();
        //Debug.Log($"[Attack] frame={Time.frameCount} phase={context.phase} control={context.control?.name} isAtk={isAttacking} isSpec={isSpecialAttacking}");
        RestoreSpriteRenderer();

        isAttacking = true;
        attackTimer = 0f;
        bool isJab = JabOrSlash(jabAttackNames);
        bool isShoot = JabOrSlash(shootAttackNames);
        animator.SetBool("Jb", isJab);
        spriteAssetLibrary = spas[normalAttackName];
        attackItem.GetComponent<SpriteLibrary>().spriteLibraryAsset = spas[normalAttackName];
        AttackHitboxPrefab normalPrefab = FindPrefabByName(normalHitboxPrefabs, normalAttackName);
        if (normalPrefab != null)
        {
           if (normalPrefab != null)
            {
                float rawAngle = Mathf.Atan2(lastMoveDir.y, lastMoveDir.x) * Mathf.Rad2Deg;
                float dirAngle = Mathf.Repeat(Mathf.Round(rawAngle / 90f) * 90f, 360f);

                float angleOffset = isJab ? -90f : 270f;
                float aimAngle = Mathf.Repeat(dirAngle + angleOffset, 360f);

                AttackHitboxPrefab instance = Instantiate(normalPrefab, transform);
                instance.transform.localPosition = Vector3.zero;
                instance.transform.localRotation = Quaternion.Euler(0f, 0f, aimAngle);

                if (!isJab && Mathf.Approximately(dirAngle, 0f)) // Facing Right
                {
                    Vector3 scale = instance.transform.localScale;
                    scale.x = -Mathf.Abs(scale.x); // Flip across local X (vertical mirror when rotated 270°)
                    instance.transform.localScale = scale;
                }

            }

/*
            if (!isJab)
            {
                Vector3 scale = instance.transform.localScale;
                scale.y *= slashFlip;
                instance.transform.localScale = scale;
                slashFlip = -slashFlip;
            } */
        }


        animator.SetBool("isWalking", false);
        animator.SetFloat("LastInputX", lastMoveDir.x);
        animator.SetFloat("LastInputY", lastMoveDir.y);
        animator.SetBool("isAttacking", true);

        if (normalAttackRoutine != null)
            StopCoroutine(normalAttackRoutine);

        normalAttackRoutine = StartCoroutine(ResetAfterNormalAttack());
    }
    public void Attack(InputAction.CallbackContext context)
    {
        if (!context.performed || PauseController.isGamePaused || isSpecialAttacking || isAttacking || animator == null)
            return;

        TriggerAttack();
    }

    private AttackHitboxPrefab FindPrefabByName(AttackHitboxPrefab[] list, string attackName)
    {
        if (list == null || string.IsNullOrEmpty(attackName))
            return null;

        foreach (AttackHitboxPrefab prefab in list)
        {
            if (prefab != null && (prefab.name == attackName || prefab.name == attackName + "Hitbox"))
                return prefab;
        }
        return null;
    }

    // Call this from an Animation Event on the final frame of Attack / SpecialAttack clips.
    public void OnAttackAnimationFinished()
    {
        isAttacking = false;
        isSpecialAttacking = false;

        if (normalAttackRoutine != null)
        {
            StopCoroutine(normalAttackRoutine);
            normalAttackRoutine = null;
        }

        if (specialAttackRoutine != null)
        {
            StopCoroutine(specialAttackRoutine);
            specialAttackRoutine = null;
        }

        RestoreSpriteRenderer();

        if (animator != null)
        {
            animator.SetBool("isAttacking", false);
            //animator.SetBool("isSpecialAttacking", false);
            animator.SetBool("isWalking", movement.sqrMagnitude > 0.0001f);
            animator.SetFloat("LastInputX", lastMoveDir.x);
            animator.SetFloat("LastInputY", lastMoveDir.y);
            animator.SetFloat("InputX", movement.x);
            animator.SetFloat("InputY", movement.y);
        }
    }

    private void RestoreSpriteRenderer()
    {
        if (spriteRenderer == null) return;

        spriteRenderer.enabled = true;
        spriteRenderer.color = Color.white;
    }

    private IEnumerator ResetAfterSpecialAttack(int stateHash)
    {
        yield return null;

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        float waitTime = (state.shortNameHash == stateHash && state.length > 0f)
            ? state.length
            : specialAttackDuration;

        float elapsed = 0f;
        while (elapsed < waitTime)
        {
            if (!PauseController.isGamePaused)
                elapsed += Time.deltaTime;
            yield return null;
        }

        OnAttackAnimationFinished();
    }

    private IEnumerator ResetAfterNormalAttack()
    {
        yield return null;

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        float waitTime = (state.IsName("Attack") && state.length > 0f)
            ? state.length
            : normalAttackDuration;

        float elapsed = 0f;
        while (elapsed < waitTime)
        {
            if (!PauseController.isGamePaused)
                elapsed += Time.deltaTime;
            yield return null;
        }

        OnAttackAnimationFinished();
    }
}
