using UnityEngine;

public static class CameraExtensions
{
    public static Vector3 GetCamForward(this Camera cam)
    {
        Vector3 forward = cam.transform.forward;
        forward.y = 0;
        return forward.normalized;
    }

    private static Vector3 GetCamRight(this Camera cam)
    {
        Vector3 right = cam.transform.right;
        right.y = 0;
        return right.normalized;
    }
}
