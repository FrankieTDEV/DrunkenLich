using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TkingDamage : MonoBehaviour
{
    public bool isTower;
    private Rigidbody2D rb;
    private UnitScript _unitScript;
    private bool isWaiting = false;
    [SerializeField] private int shield;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text shieldText;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        _unitScript = GetComponent<UnitScript>();
    }

    [SerializeField] private int hp = 15; //�.3 = 15, �.2 = 5, �.1 = 10

    public void TakeDamage(int damage, Vector2 attackerPosition)
    {
        if (isTower)
        {
            if (shield > 0)
            {
                int remainingdamage = damage - shield;
                shield = Mathf.Max(0, shield - damage * 2);

                if (remainingdamage > 0) hp -= remainingdamage * 2;
            }
            else
            {
                hp -= damage * 2;
            }
            
        }
        else
        {
            hp -= damage;
            KnockBack(attackerPosition);
        }   
            

    }

   

    private void FixedUpdate()
    {
        if(isWaiting)
        {
            rb.velocity = Vector2.zero;
        }
        
          
        if(hp <= 0)
            {
               Die(); 
            }

        DisplayHealthAndShield();
    }
    

    public void KnockBack(Vector2 attackerPosition)
    {
        _unitScript.canMove = false;
        float knockBackDir = Mathf.Sign(transform.position.x - attackerPosition.x);
          Vector2 direction = new Vector2(knockBackDir,0f);
        rb.velocity = Vector2.zero;
          rb.AddForce(direction.normalized * 25, ForceMode2D.Impulse);

        CancelInvoke(nameof(StopKnockBack));
        CancelInvoke(nameof(EnableMovement));
        
        Invoke(nameof(StopKnockBack), 0.2f);
        Invoke(nameof(EnableMovement), 0.5f);
    }

    private void EnableMovement()
    {
       // rb.constraints = RigidbodyConstraints2D.FreezeRotation;
       // rb.velocity = Vector2.zero;
        isWaiting = false; 
        _unitScript.canMove = true;
    }

    private void StopKnockBack()
    {
        isWaiting = true;
        rb.velocity = new Vector2(0f,rb.velocity.y);
       // rb.constraints = RigidbodyConstraints2D.FreezeAll;
    }
    private void Die()
    {
        Destroy(gameObject);
    }

    private void DisplayHealthAndShield()
    {
        if(isTower)
        {
            int precenthp = hp / 20 * 100;
            hpText.text = precenthp.ToString() + "%";

            shieldText.text = shield.ToString() + "%";
        }
    }
}
