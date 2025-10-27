using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent (typeof(Rigidbody))]
public class QuadrotorPdController : MonoBehaviour
{
    [Header("Physics Parameters")]
    [SerializeField] private float _mass = 1.5f;
    [SerializeField] private float _maxThrotte = 30f;
    [SerializeField] private float _maxTorque = 5f;

    [SerializeField] private float _maxPitchDeg = 20f; //Предел задания тангажа 
    [SerializeField] private float _maxYawDeg = 20f; //Крена
    [SerializeField] private float _maxRollDeg = 20f;
    [SerializeField] private float _yawRateDegPerSec = 90f;

    private float _desiredYawDeg;
    private Rigidbody _rigidbody;
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.mass = Mathf.Max(0.01f, _mass);

        _desiredYawDeg = transform.eulerAngles.y;
    }

    private void Update()
    {
        //Целевой курс из оси поворота
        float yawInput = Mathf.Clamp(Input.GetAxis("Mouse X"), min: -1f, max: 1f);
        _desiredYawDeg += yawInput * _yawRateDegPerSec * Time.deltaTime;
    }

    private void FixedUpdate()
    {
        float pitchInput = Mathf.Clamp(Input.GetAxis("Vertical"), min: -1f, max: 1f);
        float rollInput = Mathf.Clamp(Input.GetAxis("Horizontal"), min: -1f, max: 1f);

        //Тяга
        float throttleInput = Keyboard.current.spaceKey.wasPressedThisFrame? 1f: 0f;

        float targetPitch = pitchInput * _maxPitchDeg;
        float targetRoll = -rollInput * _maxRollDeg;

        float targetyawDeg = _desiredYawDeg;

        //Целевая ориентация qTarget
        Quaternion qTarget = Quaternion.Euler(targetPitch, targetyawDeg, targetRoll);
        Quaternion qCurrent = _rigidbody.rotation;

        Quaternion qError = qTarget * Quaternion.Inverse(qCurrent);

        if (qError.w < 0)
        {
            qError.x = -qError.x;
            qError.y = -qError.y;
            qError.z = -qError.z;
            qError.w = -qError.w;
        }

        //Угол-ось
        qError.ToAngleAxis(out float angleDeq, out Vector3 axis);

        //Перевод в радианы
        float angleRed = Mathf.Deg2Rad * angleDeq;

        //PD может по ориентации
        Vector3 omega = _rigidbody.angularVelocity;
        Vector3 torque = 8 * angleRed * axis  - 2.5f * omega;

        //_rigidbody.AddTorque(torque);

        float maxT = Mathf.Max(0, _maxTorque);
        if (torque.sqrMagnitude > maxT * maxT)
        {
            torque = torque.normalized * maxT;
        }

        float q = Physics.gravity.magnitude;
        float hover = q * _rigidbody.mass;

        float comanded = Mathf.Lerp(hover - 0.5f * _maxThrotte, hover + 0.5f * _maxThrotte, t:throttleInput);
        float totalThrottle = Mathf.Clamp(comanded, min:0, _maxThrotte);

        _rigidbody.AddForce(transform.up * totalThrottle, ForceMode.Force);
    }
}
