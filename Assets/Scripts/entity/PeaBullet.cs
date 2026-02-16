using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PeaBullet : MonoBehaviour
{
	public float speed=3;
    public int damage=20;
    private Vector2 _moveDirection;
    private Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (CampUtil.IsOwner(gameObject, Camp.Player2))
        {
            _moveDirection = Vector2.left;
        }
        else
        {
            _moveDirection = Vector2.right;
        }
    }
    // Update is called once per frame
    void Update()
    {
        rb.MovePosition(rb.position +_moveDirection * (speed * Time.deltaTime));
        // 获取屏幕边界
        Vector3 screenPoint = Camera.main.WorldToViewportPoint(transform.position);
    
        // 如果超出屏幕右侧
        if (screenPoint.x > 1.2f||screenPoint.x < -0.2f)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<BloodComponent>()&&CampUtil.IsEnemy(gameObject, other.gameObject))
        {
            other.gameObject.GetComponent<BloodComponent>().TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
