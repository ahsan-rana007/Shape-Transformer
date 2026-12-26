using UnityEngine;

public class TestScript : MonoBehaviour
{
    Rigidbody _rigidbodyrb;

    private void Start()
    {
        _rigidbodyrb = GetComponent<Rigidbody>();
    }
    private void FixedUpdate()
    {
        Vector3 velocity = transform.rotation * new Vector3(0, 0, Time.deltaTime * 5f);
        _rigidbodyrb.velocity = new Vector3(_rigidbodyrb.velocity.x, _rigidbodyrb.velocity.y, velocity.z);
    }

}
