using UnityEngine;

public class SwordHitbox : MonoBehaviour
{
    public int damage = 1;

    [Header("Sound")]
    public AudioClip slashSound;

    private AudioSource audioSource;

    private bool hasHit = false;

    private Collider hitboxCollider;


    void Awake()
    {
        hitboxCollider = GetComponent<Collider>();
        audioSource = GetComponent<AudioSource>();
    }


    void Start()
    {
        // Keeps the sword hitbox disabled until the attack starts
        hitboxCollider.enabled = false;
    }


    void OnEnable()
    {
        hasHit = false;
    }


    public void EnableHitbox()
    {
        hasHit = false;
        hitboxCollider.enabled = true;
    }


    public void DisableHitbox()
    {
        hitboxCollider.enabled = false;
    }


    private void OnTriggerEnter(Collider other)
    {
        SlimeHealth slime = other.GetComponent<SlimeHealth>();

        if (slime != null && !hasHit)
        {
            Debug.Log("Sword hit slime");

            slime.TakeDamage(damage);

            if (slashSound != null && audioSource != null)
            {
                Debug.Log("Playing slash sound");
                audioSource.PlayOneShot(slashSound);
            }
            else
            {
                Debug.LogWarning("Missing slash sound or AudioSource");
            }

            hasHit = true;
        }
    }
}