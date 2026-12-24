using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float damage = 10;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] public Transform target;
    [SerializeField] public Vector2 direction;

    private void Start()
    {
        Destroy(gameObject, lifetime); // clean up if it never hits anything      
    }

    private void Update()
    {
        //if a target is specified, go in the direction of the target (target is given from player movement script)
        if (target != null)
        {
            direction = ((Vector2)target.position - (Vector2)transform.position).normalized;
        }

        //if no target is found, go in the direction of the mouse (target is given from player movement script)
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //if it hits something, try to get the enemyhealth script from it and make it take the damage this bullet does
        if (other.TryGetComponent(out EnemyHealth enemy))
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
