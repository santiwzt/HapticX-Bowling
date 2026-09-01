using UnityEngine;
using Oculus.Interaction;

[RequireComponent(typeof(Rigidbody))]
public class BowlingBallRelease : MonoBehaviour
{
    [SerializeField] private Grabbable _grabbable;
    [SerializeField] private float _throwMultiplier = 1.4f;
    [SerializeField] private float _spinMultiplier = 1.0f;

    private Rigidbody _rb;
    private Transform _trackedHand;
    private Vector3 _lastPos;
    private Quaternion _lastRot;
    private Vector3 _linearVelocity;
    private Vector3 _angularVelocity;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        if (_grabbable == null) _grabbable = GetComponent<Grabbable>();
    }

    private void OnEnable() => _grabbable.WhenPointerEventRaised += OnPointerEvent;
    private void OnDisable() => _grabbable.WhenPointerEventRaised -= OnPointerEvent;

    private void OnPointerEvent(PointerEvent evt)
    {
        if (evt.Type == PointerEventType.Select)
        {
            _rb.isKinematic = true; // controlado por la mano mientras la sostiene
        }
        else if (evt.Type == PointerEventType.Unselect)
        {
            _rb.isKinematic = false;
            _rb.linearVelocity = _linearVelocity * _throwMultiplier;
            _rb.angularVelocity = _angularVelocity * _spinMultiplier;
        }
    }

    private void FixedUpdate()
    {
        // Estima velocidad lineal/angular en base al movimiento real del objeto
        _linearVelocity = (transform.position - _lastPos) / Time.fixedDeltaTime;

        Quaternion deltaRot = transform.rotation * Quaternion.Inverse(_lastRot);
        deltaRot.ToAngleAxis(out float angle, out Vector3 axis);
        if (angle > 180f) angle -= 360f;
        if (Mathf.Abs(angle) > Mathf.Epsilon)
            _angularVelocity = (angle * Mathf.Deg2Rad / Time.fixedDeltaTime) * axis;

        _lastPos = transform.position;
        _lastRot = transform.rotation;
    }
}