using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Sensor))]
public class SensorEditor : Editor
{
    void OnSceneGUI()
    {
        Sensor sensor = (Sensor)target;
        Transform eyes = sensor.duckEyes != null ? sensor.duckEyes : sensor.transform;
        Vector3 center = sensor.transform.position;

        Handles.color = Color.white;
        Handles.DrawWireDisc(center, Vector3.up, sensor.radiusSight);

        Handles.color = new Color(1f, 0.6f, 0f);
        Handles.DrawWireDisc(center, Vector3.up, sensor.radiusHearing);

        Vector3 left = DirectionFromAngle(eyes.eulerAngles.y, -sensor.angleSight / 2f);
        Vector3 right = DirectionFromAngle(eyes.eulerAngles.y, sensor.angleSight / 2f);

        Handles.color = new Color(0f, 1f, 0f, 0.1f);
        Handles.DrawSolidArc(eyes.position, Vector3.up, left, sensor.angleSight, sensor.radiusSight);

        Handles.color = Color.green;
        Handles.DrawLine(eyes.position, eyes.position + left * sensor.radiusSight);
        Handles.DrawLine(eyes.position, eyes.position + right * sensor.radiusSight);

        if (sensor.isFoxSeen && sensor.fox != null)
        {
            Handles.color = Color.red;
            Handles.DrawLine(eyes.position, sensor.fox.position);
        }

        if (sensor.isFoxHeard)
        {
            Handles.color = Color.yellow;
            Handles.DrawDottedLine(center, sensor.lastHeardPosition, 4f);
            Handles.DrawWireDisc(sensor.lastHeardPosition, Vector3.up, 0.5f);
        }
    }

    private Vector3 DirectionFromAngle(float eulerY, float angleInDegrees)
    {
        angleInDegrees += eulerY;
        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0f, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }
}
