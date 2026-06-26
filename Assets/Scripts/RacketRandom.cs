using UnityEngine;

public class RacketRandom : MonoBehaviour
{
    public Transform ball;           // Topun Transform'u (sürükle & býrak)
    public float speed = 8f;         // Hareket hýzý (units/sec)
    public float clampTop = 4.5f;    // Y üst sýnýrý (oyun alanýna göre ayarla)
    public float clampBottom = -4.5f; // Y alt sýnýrý

    void Update()
    {
        if (ball == null) return;

        // Hedef Y: topun Y'si
        float targetY = ball.position.y;

        // Yeni Y, mevcut pozisyona doðru hareket ettir (frame baðýmsýz)
        float newY = Mathf.MoveTowards(transform.position.y, targetY, speed * Time.deltaTime);

        // Sýnýrlarý uygula
        newY = Mathf.Clamp(newY, clampBottom, clampTop);

        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
