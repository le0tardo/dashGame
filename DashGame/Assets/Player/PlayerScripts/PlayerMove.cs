using UnityEngine;
using System.Collections;

public class PlayerMove : MonoBehaviour
{
    public enum MoveState
    {
        Idle,
        Aiming,
        Dashing
    }

    [Header("Move & Bounce")]
    [SerializeField] private float stopThreshold = 0.1f;
    [SerializeField] public float drag = 100f; //drag - glide = friction
    [SerializeField] public float glide = 2f;
    [SerializeField] public float bounciness = 0.85f;
    [SerializeField] private LayerMask hitLayer;
    [SerializeField] private float fallSpeed = 15f;
    [Header("Jump")]
    [SerializeField] private float jumpHeight = 4f;
    [SerializeField] private float jumpDuration = 0.6f; // Snappy airtime
    private bool isJumping = false;
    private float jumpYOffset = 0f;
    [SerializeField] float ground_y;
    [SerializeField] public MoveState moveState = MoveState.Idle;

    public Vector3 currentVelocity=Vector3.zero;
    public float maxVelocity=50;
    private CapsuleCollider capsuleCollider;
    float playerRadius;
    private SphereCollider mouseCollider;
    private Rigidbody rb;


    public bool isMoving { get; private set; } = false;
    public bool isFalling { get; private set; } = false;

    [SerializeField] private float knockbackDuration = 0.2f;
    private bool isKnockedBack = false;
    [Header("References")]
    private PlayerStats playerStats;
    [SerializeField] private PlayerAimUI playerAim;
    [SerializeField] Animator playerAnimator;
    [SerializeField] public PlayerAnimations anim;
    [SerializeField] PlayerMelee playerMelee;

    Coroutine turnRoutine=null;
    void Start()
    {
        capsuleCollider = GetComponent<CapsuleCollider>();
        playerRadius=capsuleCollider.radius;
        mouseCollider = GetComponent<SphereCollider>();
        playerStats = GetComponent<PlayerStats>();

        if (anim == null) { anim = GetComponentInChildren<PlayerAnimations>(); }

        if (playerAim == null) playerAim = GetComponent<PlayerAimUI>(); playerAim.anim=anim;

        rb= GetComponent<Rigidbody>();
        rb.isKinematic = true;

        ground_y=transform.position.y;
    }

    void Update()
    {
        if (isFalling) return;

        if (isMoving)
        {
            MoveAndBounce();
        }

        if (mouseCollider != null)
        {
            mouseCollider.enabled = !isMoving;
        }
    }

    public void SetMoveStatsAfterLevelUp()
    {
        maxVelocity = LevelManager.inst.maxSpeed;
        drag = LevelManager.inst.glide;
        bounciness = LevelManager.inst.bounce;
    }

    public void Launch(Vector3 direction, float speed)
    {
        if (isFalling || isJumping) return; //removed  ||isKnockedBack so it does not interrupt dashing    

        if(speed>maxVelocity)speed = maxVelocity;

        //arbitrary boost for feels?
        speed = speed * 1.5f;

        currentVelocity = direction * speed;

        transform.position = new Vector3(transform.position.x, ground_y, transform.position.z); //safety snap back to floor
        currentVelocity.y = 0; // Lock perfectly flat to the table surface
        isMoving = true;

        if (anim != null) anim.LaunchAnim();

    }

    private void MoveAndBounce()
    {
        float baseDrag = 100f; //needs to be larger than glide... 0 is not good... clamp at 1?
        float friction = baseDrag - glide;
        if(friction<1)friction = 1; //hard cap to avoid infinity glide

        //print("drag: " + baseDrag + ". Glide: " + glide + ". final friction = " + friction);

        currentVelocity = Vector3.MoveTowards(currentVelocity, Vector3.zero, friction * Time.deltaTime);

        // Stop check
        if (currentVelocity.magnitude <= stopThreshold)
        {
            currentVelocity = Vector3.zero;
            isMoving = false;

            if (anim != null) anim.StopAnim();
            moveState = MoveState.Idle;
            return;
        }

        // flat frame movement vectors
        Vector3 frameMovement = currentVelocity * Time.deltaTime;
        float distanceThisFrame = frameMovement.magnitude;
        Vector3 directionThisFrame = frameMovement.normalized;

        // face direction
        if (directionThisFrame != Vector3.zero)
        {
            float rotationSpeed = 15f;
            Quaternion targetRotation = Quaternion.LookRotation(directionThisFrame, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        //clean capsule dimensions dynamically //only if I dont have a capsule collider?
        float radius = (capsuleCollider != null) ? capsuleCollider.radius * transform.lossyScale.x : 0.5f;
        float height = (capsuleCollider != null) ? capsuleCollider.height * transform.lossyScale.y : 2f;
        Vector3 pointBottom = transform.position + Vector3.up * (radius - (height / 2f));
        Vector3 pointTop = transform.position + Vector3.up * ((height / 2f) - radius);

        //check layer mask
        if (Physics.CapsuleCast(pointBottom, pointTop, radius, directionThisFrame, out RaycastHit hit, distanceThisFrame,hitLayer))
        {
            // move to point of contact
            transform.position += directionThisFrame * Mathf.Max(0, hit.distance - 0.01f);
            float impactPower = currentVelocity.magnitude;
            float currentBounciness = bounciness;

            // check interface
            if (hit.collider.TryGetComponent<IHittable>(out IHittable hittable))
            {
                //currentBounciness = hittable.hitBounce; //multiply in heroScriptableObject heroBounce here

                currentBounciness = (hittable.hitBounce + bounciness) / 2;

                hittable.OnHit(hit.point, impactPower); 

                //bounce on hittable
                currentVelocity = Vector3.Reflect(currentVelocity, hit.normal) * currentBounciness;
                currentVelocity.y = 0f;
                currentVelocity = Vector3.ClampMagnitude(currentVelocity, maxVelocity);

                if (hit.collider.TryGetComponent<IEnemy>(out IEnemy enemy))
                {
                    //calculate equipmentDamage here
                    float baseImpactPower = (currentVelocity.magnitude / 10);
                    var heroImpactDamage = LevelManager.inst.impactDamage;
                    float impactDamage = Mathf.Round(heroImpactDamage * baseImpactPower);
                    var weaponDamage = LevelManager.inst.weaponDamage;
                    float finalDamage = Mathf.Round(impactDamage + weaponDamage);
                    enemy.TakeDamage(finalDamage);
                }
            }

            else
            {
                //bounce on wall
                currentVelocity = Vector3.Reflect(currentVelocity, hit.normal) * currentBounciness;
                currentVelocity.y = 0f;
                currentVelocity = Vector3.ClampMagnitude(currentVelocity, maxVelocity);

                //default feedback
                Vector3 fxPos = (hit.point + transform.position) / 2;
                HitFxManager.inst.HitFX1(fxPos, currentVelocity.magnitude / 10);
                CameraShake.inst.Shake(0.1f, 1f);
                AudioManager.inst.PlayImpactSound(currentVelocity.magnitude);

            }
        }
        else
        {
            //no collision, move forward
            transform.position += frameMovement;
        }
    }

    public void Jump()
    {
        // Safety gate: Don't jump if already jumping or falling down a hole
        if (isJumping || isFalling) return;

        StartCoroutine(JumpRoutine());
    }
    private System.Collections.IEnumerator JumpRoutine()
    {
        isJumping = true;
        float elapsedTime = 0f;
        float tableSurfaceY = transform.position.y - jumpYOffset;

        while (elapsedTime < jumpDuration)
        {

            elapsedTime += Time.unscaledDeltaTime;

            float percent = Mathf.Clamp01(elapsedTime / jumpDuration);

            float arcNormalized = 4f * percent * (1f - percent);

            jumpYOffset = arcNormalized * jumpHeight;

            Vector3 currentPos = transform.position;
            currentPos.y = tableSurfaceY + jumpYOffset;
            transform.position = currentPos;

            yield return null;
        }

        Vector3 finalPos = transform.position;
        finalPos.y = tableSurfaceY;
        transform.position = finalPos;

        jumpYOffset = 0f;
        isJumping = false;
    }
    public void StartKnockBack(Vector3 hitPos, float distance)
    {
        if (isKnockedBack || isFalling) return;
        if (currentVelocity.magnitude >= 10) return;

        Vector3 pushDirection = transform.position - hitPos;
        pushDirection.y = 0f; // Keep the calculation on a flat horizontal plane

        // fallback vector
        if (pushDirection == Vector3.zero)
        {
            pushDirection = -transform.forward;
        }

        Vector3 origin = transform.position;
        Vector3 direction = pushDirection.normalized;

        // find target destination
        Vector3 idealTargetPosition = origin + (direction * distance);
        Vector3 finalTargetPosition = idealTargetPosition;

        if (Physics.SphereCast(origin, playerRadius, direction, out RaycastHit hit, distance, hitLayer))
        {
            float safeDistance = hit.distance - 0.02f;
            safeDistance = Mathf.Max(0f, safeDistance);

            finalTargetPosition = origin + (direction * safeDistance);
        }
        StartCoroutine(KnockbackRoutine(finalTargetPosition));
    }

    IEnumerator KnockbackRoutine(Vector3 targetPosition)
    {
        isKnockedBack = true;

        currentVelocity = Vector3.zero;
        isMoving = false;

        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < knockbackDuration)
        {
            elapsedTime += Time.deltaTime;
            float percent = elapsedTime / knockbackDuration;
            float curvedPercent = Mathf.SmoothStep(0f, 1f, percent);

            transform.position = Vector3.Lerp(startPosition, targetPosition, curvedPercent);
            yield return null;
        }
        transform.position = new Vector3(transform.position.x, ground_y, transform.position.z); //safety snap back to floor
        isKnockedBack = false;
    }
    public void FaceMeleeDirection(Quaternion targetRotation)
    {
        // Stop the active turn coroutine if one is already running
        if (turnRoutine != null)
        {
            StopCoroutine(turnRoutine);
        }

        turnRoutine = StartCoroutine(TurnRoutine(targetRotation));
    }
    IEnumerator TurnRoutine(Quaternion targetRotation)
    {
        float turnDuration = 0.2f;
        Quaternion startRotation = transform.rotation;
        float elapsed = 0f;

        while (elapsed < turnDuration)
        {
            // Use unscaledDeltaTime so slow-mo timeScale doesn't slow down the rotation
            elapsed += Time.unscaledDeltaTime;

            // Calculate 0.0 to 1.0 progression factor
            float t = Mathf.Clamp01(elapsed / turnDuration);

            // Smoothly spherical-interpolate (Slerp) toward target rotation
            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);

            yield return null;
        }

        // Ensure exact final rotation is set
        transform.rotation = targetRotation;
        turnRoutine = null;
    }

    public void Fall(Vector3 holePosition)
    {
        if (!isFalling)
        {
            isFalling = true;
            isMoving = false;

            float entrySpeed = currentVelocity.magnitude;
            currentVelocity = Vector3.zero;

            AudioManager.inst.PlayHeroFallSound();
            StartCoroutine(DropDown(holePosition,entrySpeed));
            anim.FallAnim();
        }
    }
    IEnumerator DropDown(Vector3 holePos, float entrySpeed)
    {
        float centeringSpeed = Mathf.Max(entrySpeed, 5f);
        anim.DeactivateTrail();
        while (transform.position.y > -10f)
        {
            float newY = transform.position.y - (fallSpeed * Time.deltaTime);

            Vector3 targetXZ = new Vector3(holePos.x, transform.position.y, holePos.z);
            Vector3 newXZ = Vector3.MoveTowards(
                transform.position,
                targetXZ,
                centeringSpeed * Time.deltaTime
            );

            transform.position = new Vector3(newXZ.x, newY, newXZ.z);
            yield return null;
        }

        LevelManager.inst.ChangeHealth(-10);
        CameraShake.inst.Shake(0.1f, 1f);

        yield return new WaitForSeconds(1f);
        RespawnPlayer();
    }

    void RespawnPlayer()
    {
        isFalling=false;
        currentVelocity = Vector3.zero;
        moveState=MoveState.Idle;
        anim.IdleAnim();
        anim.DeactivateTrail();
        LevelManager.inst.stamina=LevelManager.inst.maxStamina;
        transform.position = LevelManager.inst.checkPoint;
    }

    public void WarpPlayer(Vector3 warpPoint)
    {
        isFalling = false;
        currentVelocity = Vector3.zero;
        moveState = MoveState.Idle;
        anim.IdleAnim();
        transform.position=warpPoint;
    }
}