using UnityEngine;

public class SnowballBehaviour : MonoBehaviour
{
    [Header("References")] // I like this thing.
    [SerializeField] private GameObject snowball; // Reference to the snowball GameObject.

    [Header("LayerMasks")] // I don't like this thing.
    [SerializeField] private LayerMask whatDestroysSnowball;

    [Header("SnowballStats")]
    [SerializeField] private float snowballSpeed = 15f; // Speed of the snowball.
    [SerializeField] private float physicsSnowballSpeed = 18f;
    [SerializeField] private float snowballGravity = 3f; // Gravity for physics snowball.

    [Header("DamageStats")]
    [SerializeField] private float normalSnowballDamage = 0.5f; // Damage dealt by normal snowball.
    [SerializeField] private float physicsSnowballDamage = 1f; // Damage dealt by physics snowball.
    private float damage;

    [Header("Variables")]
    private float snowballDespawn = 5f; // Time in seconds before the snowball despawns.

    public enum SnowballType // whatever enum means...
            {
        Normal,
        Physics
    }
    public SnowballType snowballType;

    private Rigidbody2D rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Change Rb stats based on snowball type.
        SetRBStats();
        InitializeSnowballStats(); // Changed SetStraightVelocity to InitializeSnowballStats for better clarity.
    }

    private void FixedUpdate()
    {
        if (snowballType == SnowballType.Physics)
        {
            transform.right = rb.linearVelocity;
        }
    }

    private void InitializeSnowballStats()
    {
        if (snowballType == SnowballType.Normal)
        {
            SetStraightVelocity();
            damage = normalSnowballDamage;
        }
        else if (snowballType == SnowballType.Physics)
        {
            SetPhysicsVelocity();
            damage = physicsSnowballDamage;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // is the collision within the layermask.
        if ((whatDestroysSnowball.value & (1 << collision.gameObject.layer)) > 0)
        {
            // Destroy snowball.
            Destroy(snowball);

            //IDamageable I love u<3
            IDamageable iDamageable = collision.gameObject.GetComponent<IDamageable>();
            if (iDamageable != null)
            {
                iDamageable.Damage(damage); // Apply damage to the object that implements IDamageable.
            }
        }
    }
    void Update()
    {
        DespawnTimer();
    }
    private void DespawnTimer()
    { 
            Destroy(snowball, snowballDespawn);
    }

    private void SetStraightVelocity()
    {
        rb.linearVelocity = transform.right * snowballSpeed; // Set the velocity of the snowball to move straight in the direction it is facing.
    }

    private void SetPhysicsVelocity()
            {
        rb.linearVelocity = transform.right * physicsSnowballSpeed; 
    }

    private void SetRBStats()
    {
        if (snowballType == SnowballType.Normal)
        {
            rb.gravityScale = 0; // No gravity for normal snowball.
        }
        else if (snowballType == SnowballType.Physics)
        {
            rb.gravityScale = snowballGravity; // Gravity for physics snowball.
        }
    }
}
