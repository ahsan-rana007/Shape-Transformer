using UnityEngine;

public class StickManController : MonoBehaviour
{
    [SerializeField] private Animator anim;
    PlayerController controller;
    Rigidbody rb;

    AudioSource audio;
    private int id = Animator.StringToHash("Blend");
    private int fall = Animator.StringToHash("Fall");

    public float balloonForce;
    private void OnEnable()
    {
        anim = GetComponentInChildren<Animator>();
        controller = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();
        anim.SetFloat(id,0f);
        audio = GetComponent<AudioSource>();
        audio.enabled = true;
    }
    private void OnCollisionStay(Collision other)
    {
        if (other.collider.CompareTag("Climb_Wall"))
        {
            audio.enabled = false;
            anim.SetFloat(id, 1f);
            Vector3 velocity = transform.rotation * new Vector3(0, Time.deltaTime * 75f, 0);
            GetComponent<Rigidbody>().velocity = velocity;
         
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.CompareTag("Climb_Wall"))
        {
            audio.enabled = true;
            anim.SetFloat(id, 0f);
        }
        
    }
    private void OnTriggerEnter(Collider other)
    {
        var balloon = other.gameObject.GetComponent<Balloon>();
        if (balloon != null)
        {
            BalloonHit();
        }
    }
    private void BalloonHit()
    {
        audio.enabled = false;
        controller.canMove = false;
        anim.SetTrigger(fall);
        rb.AddForce(-Vector3.forward * balloonForce, ForceMode.Impulse);
    }
}