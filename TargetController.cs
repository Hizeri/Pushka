using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class TargetController : MonoBehaviour
{
    [Header("Visual")]
    [SerializeField] private Renderer targetRenderer;
    [SerializeField]
    private Color[] possibleColors = new Color[] {
        Color.red, Color.blue, Color.green, Color.yellow, Color.magenta
    };

    [Header("Boundary Settings")]
    [SerializeField] private Vector3 boundarySize = new Vector3(15, 5, 15);
    [SerializeField] private Transform boundaryCenter; // Центр зоны (TargetSpawner)

    private Rigidbody rb;
    private float mass;
    private float radius;
    private float speed;

    public void Initialize(float mass, float radius, float speed, Transform spawnerTransform)
    {
        this.mass = mass;
        this.radius = radius;
        this.speed = speed;
        this.boundaryCenter = spawnerTransform;

        rb = GetComponent<Rigidbody>();
        rb.mass = mass;

        // Устанавливаем масштаб
        transform.localScale = Vector3.one * (radius * 2f);

        // Случайный цвет
        if (targetRenderer != null)
        {
            Color randomColor = possibleColors[Random.Range(0, possibleColors.Length)];
            targetRenderer.material.color = randomColor;
        }

        // Случайное горизонтальное движение
        Vector3 randomDirection = new Vector3(
            Random.Range(-1f, 1f),
            0,
            Random.Range(-1f, 1f)
        ).normalized;

        rb.linearVelocity = randomDirection * speed;
    }

    private void FixedUpdate()
    {
        if (boundaryCenter == null) return;

        KeepInBoundary();
    }

    private void KeepInBoundary()
    {
        Vector3 currentPosition = transform.position;
        Vector3 boundaryPos = boundaryCenter.position;

        // Границы куба
        float minX = boundaryPos.x - boundarySize.x;
        float maxX = boundaryPos.x + boundarySize.x;
        float minY = boundaryPos.y - boundarySize.y;
        float maxY = boundaryPos.y + boundarySize.y;
        float minZ = boundaryPos.z - boundarySize.z;
        float maxZ = boundaryPos.z + boundarySize.z;

        // Проверяем выход за границы и отражаем скорость
        bool hitBoundary = false;

        // X граница
        if (currentPosition.x < minX)
        {
            currentPosition.x = minX;
            rb.linearVelocity = new Vector3(-rb.linearVelocity.x, rb.linearVelocity.y, rb.linearVelocity.z);
            hitBoundary = true;
        }
        else if (currentPosition.x > maxX)
        {
            currentPosition.x = maxX;
            rb.linearVelocity = new Vector3(-rb.linearVelocity.x, rb.linearVelocity.y, rb.linearVelocity.z);
            hitBoundary = true;
        }

        // Y граница
        if (currentPosition.y < minY)
        {
            currentPosition.y = minY;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, -rb.linearVelocity.y, rb.linearVelocity.z);
            hitBoundary = true;
        }
        else if (currentPosition.y > maxY)
        {
            currentPosition.y = maxY;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, -rb.linearVelocity.y, rb.linearVelocity.z);
            hitBoundary = true;
        }

        // Z граница
        if (currentPosition.z < minZ)
        {
            currentPosition.z = minZ;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y, -rb.linearVelocity.z);
            hitBoundary = true;
        }
        else if (currentPosition.z > maxZ)
        {
            currentPosition.z = maxZ;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y, -rb.linearVelocity.z);
            hitBoundary = true;
        }

        // Применяем исправленную позицию
        if (hitBoundary)
        {
            transform.position = currentPosition;
            // Немного уменьшаем скорость при отскоке для реализма
            rb.linearVelocity *= 0.9f;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Проверяем попадание снаряда
        if (collision.gameObject.CompareTag("Projectile"))
        {
            Debug.Log("Target hit!");
            GameManager.Instance?.RegisterHit();
            Destroy(gameObject);
        }
    }

    // Визуализация границ в редакторе
    private void OnDrawGizmosSelected()
    {
        if (boundaryCenter != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(boundaryCenter.position, boundarySize * 2);
        }
    }
}