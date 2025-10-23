using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 25f;
    [SerializeField] private float lifetime = 5f;
    private Vector3 direction = Vector3.forward;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    public void setDirection(Vector3 dir)
    {
        if (dir.sqrMagnitude > 0.001f)
        {
            direction = dir.normalized;
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == null) return;

        if (other.CompareTag("Enemy"))
        {
            Destroy(other.gameObject); // Destruye solo ese enemigo
            Destroy(gameObject);       // Destruye la bala
        }
        else if (!other.CompareTag("Player"))
        {
            Destroy(gameObject); // Destruye la bala al chocar con el entorno
        }
    }
}