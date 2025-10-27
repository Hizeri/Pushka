using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Follow Target")]
    [SerializeField] private Transform target; // Пушка или основание пушки

    [Header("Camera Position")]
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -3); // Смещение от пушки
    [SerializeField] private float followSpeed = 5f;

    [Header("Look Settings")]
    [SerializeField] private bool lookAtTarget = true;
    [SerializeField] private float rotationSpeed = 3f;

    private void LateUpdate()
    {
        if (target == null) return;

        // Позиция камеры
        Vector3 targetPosition = target.position + target.TransformDirection(offset);
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);

        // Поворот камеры
        if (lookAtTarget)
        {
            Quaternion targetRotation = Quaternion.LookRotation(target.position - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}