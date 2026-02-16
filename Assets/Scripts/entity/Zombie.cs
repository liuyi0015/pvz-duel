
using System.Collections;
using UnityEngine;

public enum ZombieState
{
    Move,
    Eat,
    Disable
}
public class Zombie : MonoBehaviour
{
    private static readonly int Eating = Animator.StringToHash("eating");
    private Rigidbody2D _rb;
    private Animator _anim;
    private ZombieState _state=ZombieState.Move;
    public float speed = 10f;
    private BloodComponent _eatTarget;
    public int eatInterval = 100;//每100帧吃一次
    private int _eatTimer = 0;
    public int eatDamage = 10;
    public float waitTimeAfterDie=2f;
    public BloodComponent bloodC;
    private Vector2 _moveDirection=Vector2.zero;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>();
        if (CampUtil.IsOwner(gameObject, Camp.Player1))
        {
            transform.localScale = new Vector3(-1, 1, 1);
            _moveDirection =Vector2.right;
        }else
        {
            _moveDirection = Vector2.left;
        }
        bloodC = GetComponent<BloodComponent>();
        bloodC.OnHealthChanged += AfterHealthChanged;
    }

    // Update is called once per frame
    void Update()
    {
        if (_state == ZombieState.Move) {
            _rb.MovePosition(_rb.position+_moveDirection * (Time.deltaTime * speed));
        }else if (_state == ZombieState.Eat) {
            _eatTimer++;
            if (_eatTimer >= eatInterval)
            {
                _eatTarget.TakeDamage(eatDamage);
                _eatTimer = 0;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<BloodComponent>() != null&&CampUtil.IsEnemy(gameObject, other.gameObject))
        {
            _anim.SetBool(Eating, true);
            _state = ZombieState.Eat;
            _eatTarget = other.GetComponent< BloodComponent>();
            _eatTimer = 0;
        }else if (other.gameObject.CompareTag("sun"))
        { 
            other.GetComponent<Sun>().Collect(GetComponent<CampComponent>().camp);
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (_state == ZombieState.Disable) return;//防止销毁碰撞器时被调用
        if (other.GetComponent<BloodComponent>() != null&&CampUtil.IsEnemy(other.gameObject, gameObject))
        {
            _anim.SetBool(Eating, false);
            _state = ZombieState.Move;
            _eatTarget = null;
            _eatTimer = 0;
        }
    }


    public void AfterHealthChanged(int health)
    {
        float hpPercent=(float)health / 100;
        if (hpPercent < 0.5f)
        {
            _anim.SetTrigger("losehead");
        }
        if ( health <= 0&&_state != ZombieState.Disable)
        {
            _state = ZombieState.Disable;
            _anim.SetTrigger("die");
            GetComponent<Collider2D>().enabled = false;
            StartCoroutine(DestroyAfter(waitTimeAfterDie)); // 启动延迟销毁协程
        }
    }
    private IEnumerator DestroyAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }
}
