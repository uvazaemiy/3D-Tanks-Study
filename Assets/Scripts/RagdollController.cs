using UnityEngine;

public class RagdollController : MonoBehaviour
{
    [SerializeField] private Rigidbody[] allRbs;
    [SerializeField] private Animator Animator;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            foreach (Rigidbody rb in allRbs)
                rb.isKinematic = !rb.isKinematic;
            
            Animator.enabled = !Animator.enabled;
        }
    }
}
