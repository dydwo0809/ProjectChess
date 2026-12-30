using UnityEngine;

public class Projectile : MonoBehaviour
{
    Monster target;
    int attackDamage;
    float speed = 5f;

    public void Init(Monster target, int attackDamage)
    {
        this.target = target;
        this.attackDamage = attackDamage;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 targetPos = target.gameObject.transform.position;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        float distSqr = (targetPos - transform.position).sqrMagnitude;

        if (distSqr < 0.5 * 0.5)
        {
            print("µµÂø");
            target.TakeDamage(attackDamage);
            Destroy(target.gameObject);
        }
    }
}
