using UnityEngine;

public class SimplyPhysicsEngine : MonoBehaviour
{
    [Header("Физические параметры")]
    [SerializeField] private float _mass;
    [SerializeField] private bool _isGravity;
    [SerializeField] private float _dragCoefficient = 0.1f;
    [SerializeField] private Vector3 _windForce;

    private ForceVisualizers1 _forceVisualizers1;
    private Vector3 _netForce;
    private Vector3 _velocity;

    private void Start()
    {
        _forceVisualizers1 = GetComponent<ForceVisualizers1>();
    }

    private void FixedUpdate()
    {
        _netForce = Vector3.zero;
        _forceVisualizers1.ClearForce();

        if (_isGravity)
        {
            Vector3 gravity = Physics.gravity * _mass;
            ApplyForce(gravity, Color.cyan, name: "Gravity");
        }

        //wind
        ApplyForce(_windForce, Color.blue, name: "WindForce");

        Vector3 acceleration = _netForce / _mass;
        IntegrateMotion(acceleration);

        _forceVisualizers1.AddForce(_netForce, Color.red, name: "ForceMain");
    }
    private void ApplyForce(Vector3 force, Color colorForce, string name)
    {
        _netForce += force;
        _forceVisualizers1.AddForce(force, colorForce, name);
    }

    private void IntegrateMotion(Vector3 acceleration)
    {
        _velocity += acceleration * Time.fixedDeltaTime;
        transform.position += _velocity * Time.fixedDeltaTime;
    }
}
