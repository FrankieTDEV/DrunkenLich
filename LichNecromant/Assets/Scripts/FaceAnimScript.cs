using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FaceAnimScript : MonoBehaviour
{
    private TkingDamage _tkingDamage;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    [SerializeField] private GameObject myTower;

    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _tkingDamage = myTower.GetComponent<TkingDamage>();
        StartCoroutine(SpriteFlip());
    }

    private void Update()
    {
        _animator.SetInteger("shieldAnim", _tkingDamage.shield);
    }

    private IEnumerator SpriteFlip()
    {
        while(true)
        {
            _spriteRenderer.flipX = true;
            yield return new WaitForSeconds(Random.Range(0.1f, 2));
            _spriteRenderer.flipX = false;
            yield return new WaitForSeconds(Random.Range(0.1f, 2));
        }
    }

    public IEnumerator Spawning()
    {
        _animator.SetBool("IsSpawning", true);
        yield return new WaitForSeconds(1);
        _animator.SetBool("IsSpawning", false);
    }
}
