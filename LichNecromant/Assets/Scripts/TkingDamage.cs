using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class TkingDamage : MonoBehaviour
{
    private int i = 0;
    public bool isTower;
    private Rigidbody2D rb;
    private UnitScript _unitScript;
    private bool isWaiting = false;
    public int shield;
    [SerializeField] private GameObject beerPuddle;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text shieldText;
    [SerializeField] private Sprite[] sprites;
    private SpriteRenderer sp;
    private Animator _animator;
    [SerializeField] private GameObject LoosePanel;
    [SerializeField] private GameObject WinPanel;
    private bool isDying = false;
    private AudioSource ad;
    public AudioClip looseClip;


    private void Start()
    {
        if(gameObject.GetComponent<Animator>() != null) _animator = GetComponent<Animator>();
            rb = GetComponent<Rigidbody2D>();
        _unitScript = GetComponent<UnitScript>();
        sp = GetComponent<SpriteRenderer>();
        ad = GameObject.Find("Sound").GetComponent<AudioSource>();
    }

    [SerializeField] public int hp = 15; //�.3 = 15, �.2 = 5, �.1 = 10

    public void TakeDamage(int damage, Vector2 attackerPosition)
    {
        if (isTower)
        {
            if (shield > 0)
            {
                int remainingdamage = damage - shield;
                shield = Mathf.Max(0, shield - damage * 2);
                UpdateSprites();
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

   

    private void Update()
    {
        UpdateSprites();
        if (isWaiting)
        {
            rb.velocity = Vector2.zero;
        }
        
          
        if(hp <= 0)
            {
            if(_unitScript != null)_unitScript.canMove = false;
            if(!isDying)
            {
                Invoke(nameof(Die), 0.5f); 
            }
           
            
            }

        DisplayHealthAndShield();

        if (gameObject.GetComponent<Animator>() != null) _animator.SetInteger("healthAnim", hp);
    }
    

    public void KnockBack(Vector2 attackerPosition)
    {
        _unitScript.canMove = false;
        float knockBackDir = Mathf.Sign(transform.position.x - attackerPosition.x);
          Vector2 direction = new Vector2(knockBackDir,0f);
        rb.velocity = Vector2.zero;
          rb.AddForce(direction.normalized * 8, ForceMode2D.Impulse);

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
        CancelInvoke(nameof(EnableMovement));
        Destroy(gameObject);
        if (i == 0)
        {
            if (beerPuddle != null)
            {
                Instantiate(beerPuddle, new Vector2(transform.position.x, -4.83f), Quaternion.identity);
                i++;
            }
        }
        if(isTower)
        {
            if (gameObject.CompareTag("AllyTower"))
            {
                LoosePanel.SetActive(true);
                ad.PlayOneShot(looseClip);
                Time.timeScale = 0f;
            }
            else if(gameObject.CompareTag("EnemyTower"))
            {
                WinPanel.SetActive(true);
                Time.timeScale = 0f;
            }
        }
               

    }

    private void DisplayHealthAndShield()
    {
        if(isTower)
        {
            int precenthp = hp * 100 / 20;
            hpText.text = precenthp.ToString() + "%";

            shieldText.text = shield.ToString() + "%";
        }
    }

    private void UpdateSprites()
    {
        if (sprites.Length > 0)
        {

            if (shield <= 0) sp.sprite = sprites[0];
            else if (shield > 0 && shield < 26) sp.sprite = sprites[1];
            else if (shield > 25 && shield < 51) sp.sprite = sprites[2];
            else if (shield > 50 && shield < 76) sp.sprite = sprites[3];
            else if (shield > 75) sp.sprite = sprites[4];
        }
    }
}
