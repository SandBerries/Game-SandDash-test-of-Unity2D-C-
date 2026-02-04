using UnityEngine;

public class CameraFlipMarker : MonoBehaviour
{
    public Transform player;
    public Transform cameraTransform;

    public float flipAngle = 180f;      // угол переворота
    public float flipDuration = 0.4f;   // длительность анимации

    private bool triggered = false;
    private float startAngle;
    private float targetAngle;
    private float timer;

    void Update()
    {
        // Проверяем, прошёл ли игрок маркер
        if (!triggered && player.position.x >= transform.position.x)
        {
            triggered = true;
            startAngle = cameraTransform.eulerAngles.z;
            targetAngle = startAngle + flipAngle;
            timer = 0f;
        }

        // Анимация поворота
        if (triggered && timer < flipDuration)
        {
            timer += Time.deltaTime;
            float t = timer / flipDuration;

            float angle = Mathf.LerpAngle(startAngle, targetAngle, EaseInOut(t));
            cameraTransform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    // Плавность как в Geometry Dash
    float EaseInOut(float t)
    {
        return t * t * (3f - 2f * t);
    }
}
