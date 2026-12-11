using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TkingDamage : MonoBehaviour
{
    public bool isTower;
    private Rigidbody2D rb;
    private UnitScript _unitScript;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        _unitScript = GetComponent<UnitScript>();
    }

    [SerializeField] private int hp = 15; //�.3 = 15, �.2 = 5, �.1 = 10

    public void TakeDamage(int damage, Vector2 attackerPosition)
    {
        if (isTower) hp -= damage * 2;
        else hp -= damage;
      KnockBack(attackerPosition);

    }

    private void EnableMovement()
    {
        _unitScript.canMove = true;
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            _unitScript.canMove = false;
        Vector2 direction = new Vector2(-_unitScript.direction,0);
        rb.AddForce(new Vector2(10,0), ForceMode2D.Force);
        Invoke(nameof(EnableMovement), 0.3f);

        }
    }

    public void KnockBack(Vector2 attackerPosition)
    {
        _unitScript.canMove = false;
        float knockBackDir = Mathf.Sign(transform.position.x - attackerPosition.x);
          Vector2 direction = new Vector2(knockBackDir,0.2f);
          rb.AddForce(direction.normalized * 10, ForceMode2D.Impulse);
           CancelInvoke(nameof(EnableMovement));
    Invoke(nameof(EnableMovement), 3f);
    }
}
