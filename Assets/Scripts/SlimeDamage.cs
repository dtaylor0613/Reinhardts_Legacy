using UnityEngine;

public class SlimeDamage : MonoBehaviour
{
    [Header("Damage")]
    public int baseDamage = 1;
    public int damage = 1;

    public float damageCooldown = 1f;

    private bool canDamage = true;


    void Start()
    {
        damage = baseDamage;
    }


    public void SetWaveDifficulty(int wave)
    {
        damage = baseDamage + (wave - 1);

        Debug.Log(
            "Slime damage increased to " + damage +
            " on wave " + wave
        );
    }


    private void OnTriggerStay(Collider other)
    {
        if (!canDamage)
            return;


        PlayerHealth player = other.GetComponent<PlayerHealth>();

        if (player != null)
        {
            player.TakeDamage(damage);

            Debug.Log(
                "Slime dealt " + damage + " damage"
            );

            StartCoroutine(DamageCooldown());
        }
    }


    System.Collections.IEnumerator DamageCooldown()
    {
        canDamage = false;

        yield return new WaitForSeconds(damageCooldown);

        canDamage = true;
    }
}