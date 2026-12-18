using UnityEngine;

/// <summary>
/// Copies the scale of another object every frame. The title on the page under the top one uses it,
/// so it breathes together with the real title and nothing jumps when the pages swap.
/// </summary>
public class FollowScale : MonoBehaviour
{
    [SerializeField] private Transform target;

    private void LateUpdate()
    {
        if (target != null)
        {
            transform.localScale = target.localScale;
        }
    }
}
