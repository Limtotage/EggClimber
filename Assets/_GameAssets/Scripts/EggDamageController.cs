using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EggDamageController : MonoBehaviour
{
    [SerializeField] int maxHits = 2;
    [SerializeField] float damageThreshold = 3f;
    [SerializeField] float damageCooldown = 1f;
    [SerializeField] SpriteRenderer eggSpriteRenderer;
    [SerializeField] GameObject smokeFX;
    [SerializeField] Sprite[] CrackedEggSprites;
    [SerializeField] private bool canTakeDamage = true;
    private int currentHits;

    void Start()
    {

        currentHits = 0;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!canTakeDamage) return;
        float impactForce = collision.relativeVelocity.magnitude;
        Debug.Log("Çarpma kuvveti: " + impactForce);
        if (impactForce >= damageThreshold)
        {
            Debug.Log("Egg is damaged");
            canTakeDamage = false;
            TakeDamage();
        }
    }
    void TakeDamage()
    {
        currentHits++;
        Invoke(nameof(ResetDamage), damageCooldown);
        if (smokeFX != null)
        {
            Instantiate(smokeFX, transform.position, Quaternion.identity);
        }

        Debug.Log("Yumurta hasar aldı! " + currentHits + "/" + maxHits);
        if (currentHits - 1 < CrackedEggSprites.Length)
        {
            eggSpriteRenderer.sprite = CrackedEggSprites[currentHits - 1];
        }

        if (currentHits >= maxHits)
        {
            CrackEgg();
        }
    }
    void ResetDamage()
    {
        canTakeDamage = true;
    }

    void CrackEgg()
    {
        Debug.Log("Yumurta kırıldı!");
        GameManager.Instance.GameOver();
    }
}
