using UnityEngine;

public class MirrorController : MonoBehaviour
{
    [Header("Referencias del Espejo")]
    [SerializeField] Transform playerCamera;
    [SerializeField] Transform mirrorPlane;

    private void LateUpdate()
    {
        if (playerCamera == null || mirrorPlane == null) return;

        // Place camera just in front of the mirror surface so the wall behind never blocks it
        Vector3 mirrorNormal = mirrorPlane.forward;
        transform.position = mirrorPlane.position + mirrorNormal * 0.03f;

        // Compute reflected view direction based on player position relative to mirror
        Vector3 incomingDir = (mirrorPlane.position - playerCamera.position).normalized;
        Vector3 reflectedDir = Vector3.Reflect(incomingDir, mirrorNormal);

        // Keep reflection pointing outward from the mirror face
        if (Vector3.Dot(reflectedDir, mirrorNormal) < 0.05f)
            reflectedDir = mirrorNormal;

        transform.rotation = Quaternion.LookRotation(reflectedDir, Vector3.up);
    }
}
