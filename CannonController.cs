using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(TraectoryRenderer))]
public class CannonController : MonoBehaviour
{
    [Header("Cannon Controls")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float barrelTiltSpeed = 45f; // Скорость наклона дула

    [Header("Shooting")]
    [SerializeField] private Transform _launchPoint;
    [SerializeField] private float _muzzleVelocity = 20;
    [SerializeField, Range(0, 85)] private float _muzzleAngle = 20;
    [Space]
    [SerializeField] private QuadraticDag _shootRound;

    [Header("Projectile Random Parameters")]
    [SerializeField] private float minMass = 0.5f;
    [SerializeField] private float maxMass = 3f;
    [SerializeField] private float minRadius = 0.05f;
    [SerializeField] private float maxRadius = 0.3f;

    [Header("Other Physics")]
    [SerializeField] private float _dragCoefficient = 0.47f;
    [SerializeField] private float _airDensity = 1.225f;
    [SerializeField] private Vector3 _wind = Vector3.zero;

    private TraectoryRenderer _trajectoryRenderer;
    private float _currentMass;
    private float _currentRadius;
    private Transform _cannonBase;
    private bool _hasGeneratedParams = false;

    // Ограничения угла наклона
    private float _minBarrelAngle = 5f;
    private float _maxBarrelAngle = 85f;

    private void Start()
    {
        _trajectoryRenderer = GetComponent<TraectoryRenderer>();

        // Находим основание пушки
        _cannonBase = transform.parent;
        if (_cannonBase == null)
        {
            _cannonBase = transform;
        }
    }

    private void Update()
    {
        HandleMovement();
        HandleBarrelTilt();
        HandleShooting();
    }

    private void HandleMovement()
    {
        // Movement W/S - forward/backward, A/D - left/right
        Vector3 moveInput = Vector3.zero;
        if (Keyboard.current.wKey.isPressed) moveInput.z += 1;
        if (Keyboard.current.sKey.isPressed) moveInput.z -= 1;
        if (Keyboard.current.dKey.isPressed) moveInput.x += 1;
        if (Keyboard.current.aKey.isPressed) moveInput.x -= 1;

        _cannonBase.Translate(moveInput * moveSpeed * Time.deltaTime);

        // Rotation Q/E - поворот всей пушки
        float rotationInput = 0;
        if (Keyboard.current.eKey.isPressed) rotationInput += 1;
        if (Keyboard.current.qKey.isPressed) rotationInput -= 1;

        _cannonBase.Rotate(0, rotationInput * rotationSpeed * Time.deltaTime, 0);
    }

    private void HandleBarrelTilt()
    {
        // Наклон дула вверх/вниз - R/T
        float tiltInput = 0;
        if (Keyboard.current.rKey.isPressed) tiltInput += 1;    // R - вверх
        if (Keyboard.current.tKey.isPressed) tiltInput -= 1;    // T - вниз

        if (tiltInput != 0)
        {
            // Меняем угол наклона
            _muzzleAngle += tiltInput * barrelTiltSpeed * Time.deltaTime;

            // Ограничиваем угол
            _muzzleAngle = Mathf.Clamp(_muzzleAngle, _minBarrelAngle, _maxBarrelAngle);

            Debug.Log($"Barrel angle: {_muzzleAngle:F1}°");
        }
    }

    private void HandleShooting()
    {
        if (_launchPoint == null) return;

        // Генерируем параметры ТОЛЬКО при нажатии клавиш управления
        bool isMoving = Keyboard.current.wKey.isPressed || Keyboard.current.sKey.isPressed ||
                       Keyboard.current.aKey.isPressed || Keyboard.current.dKey.isPressed ||
                       Keyboard.current.qKey.isPressed || Keyboard.current.eKey.isPressed ||
                       Keyboard.current.rKey.isPressed || Keyboard.current.tKey.isPressed; // Добавили R/T

        if (isMoving && !_hasGeneratedParams)
        {
            GenerateRandomProjectileParams();
            _hasGeneratedParams = true;
        }

        // Всегда показываем траекторию с текущими параметрами
        Vector3 v0 = CalculateVelocityVector(_muzzleAngle);
        _trajectoryRenderer.DrawVacuum(_launchPoint.position, startVelocity: v0);

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            // Обновляем параметры перед выстрелом
            GenerateRandomProjectileParams();
            Fire(v0);
        }
    }

    private void GenerateRandomProjectileParams()
    {
        _currentMass = Random.Range(minMass, maxMass);
        _currentRadius = Random.Range(minRadius, maxRadius);

        Debug.Log($"New projectile: Mass={_currentMass:F2}, Radius={_currentRadius:F2}");
    }

    private void Fire(Vector3 initialVelocity)
    {
        if (_shootRound == null)
        {
            Debug.LogError("ShootRound prefab is null!");
            return;
        }

        // Спавним немного впереди от дула
        Vector3 spawnPosition = _launchPoint.position + _launchPoint.forward * 0.3f;
        Debug.Log($"Spawning projectile at: {spawnPosition}");

        GameObject newShootRound = Instantiate(_shootRound.gameObject, spawnPosition, Quaternion.identity);
        Debug.Log($"Projectile created: {newShootRound.name}");

        QuadraticDag quadraticDrag = newShootRound.GetComponent<QuadraticDag>();
        if (quadraticDrag == null)
        {
            Debug.LogError("QuadraticDrag component not found on projectile!");
            return;
        }

        quadraticDrag.SetPhysicalParametrs(_currentMass, _currentRadius, _dragCoefficient, _airDensity, _wind, initialVelocity);

        // Масштабируем снаряд
        newShootRound.transform.localScale = Vector3.one * (_currentRadius * 2f);
       

        Debug.Log($"Fired! Mass: {_currentMass}, Radius: {_currentRadius}, Velocity: {initialVelocity.magnitude}");
    }

    private Vector3 CalculateVelocityVector(float angle)
    {
        // Рабочий вариант - поворот направления дула
        Quaternion angleRotation = Quaternion.AngleAxis(-angle, _launchPoint.right);
        Vector3 velocity = angleRotation * _launchPoint.forward * _muzzleVelocity;
        return velocity;
    }

    // Опционально: показываем текущий угол в UI
    private void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 20;
        style.normal.textColor = Color.white;

        GUI.Label(new Rect(10, 40, 300, 30), $"Barrel Angle: {_muzzleAngle:F1}°", style);
    }
}