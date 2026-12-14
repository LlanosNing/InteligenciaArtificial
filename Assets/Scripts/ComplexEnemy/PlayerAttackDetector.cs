using System.Collections;
using UnityEngine;

public class PlayerAttackDetector : MonoBehaviour
{
    [SerializeField] private Vector3 originOffset;
    [SerializeField] private Vector3 detectorSize = Vector3.one;
    [SerializeField] private LayerMask detectionLayers;
    //Cuánto tiempo queda deshabilitado el detector cuando ve un ataque
    [SerializeField] private float detectionCooldown = 1;
    private bool canDetect = true;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.rebeccaPurple;
        Gizmos.DrawWireCube(transform.position + transform.TransformDirection(originOffset), detectorSize);
    }

    //Como se va a usar desde otro scripts, devuelve TRUE si detecta algún ataque 
    public bool Detect()
    {
        //Si no puede detectar, siempre devuelve FALSE
        if (canDetect == false)
        {
            return false;
        }

        Collider[] colliders = Physics.OverlapBox(transform.position + transform.TransformDirection(originOffset), detectorSize * 0.5f, transform.rotation, detectionLayers);

        //Si detecta algún collider, impide que bloquee durante un tiempo
        if (colliders.Length > 0)
        {
            canDetect = false;
            StartCoroutine(EnableDetectionCrt());
            return true;
        }
        
        return false;
    }

    IEnumerator EnableDetectionCrt()
    {
        yield return new WaitForSecondsRealtime(detectionCooldown);
        canDetect = true;
    }
}
