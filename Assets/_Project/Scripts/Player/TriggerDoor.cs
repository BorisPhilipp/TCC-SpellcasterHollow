using UnityEngine;

public class TriggerDoor : MonoBehaviour
{
    private Animator _doorAnimator;
    void Start()
    {
        _doorAnimator = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == ("Player"))
        {
            _doorAnimator.SetTrigger("Open");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == ("Player"))
        {
            _doorAnimator.SetTrigger("Closed");
        }
    }
}
