using System.Collections.Generic;
using UnityEngine;

public class SoundEmitter : MonoBehaviour
{
    public LayerMask maskDuck;

    [Header("Debug")]
    public bool showSoundGizmo = true;
    public float gizmoDuration = 0.3f;

    private float lastRadius;
    private float lastEmitTime = -10f;
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void EmitSound(float radiusSound)
    {
        lastRadius = radiusSound;
        lastEmitTime = Time.time;

        Collider[] detectedDucks = Physics.OverlapSphere(transform.position, radiusSound, maskDuck);

        HashSet<Sensor> sensorListener = new HashSet<Sensor>();

        foreach (Collider duck in detectedDucks)
        {
            Sensor sensor = duck.GetComponentInParent<Sensor>();
            if (sensor != null && sensorListener.Add(sensor)) sensor.HearSound(transform.position);
        }
    }

    private void OnDrawGizmos()
    {
        if (!showSoundGizmo || !Application.isPlaying) return;
        if (Time.time - lastEmitTime > gizmoDuration) return;

        Gizmos.color = new Color(1f, 0.6f, 0f);
        Gizmos.DrawWireSphere(transform.position, lastRadius);
    }
}
