using UnityEngine;

public class DesaparecerPlatforms : MonoBehaviour
{
    public float timer;
    public float currentTimer;
    Vector3 startPos;

    private void OnEnable()
    {
        currentTimer = timer;
        startPos = transform.position;
    }
    private void Update()
    {
       currentTimer -= Time.deltaTime;
        if(currentTimer <= 0)
        {
            gameObject.SetActive(false);
        }
    }
    public void Respawn()
    {
        currentTimer = timer;
        transform.position = startPos;
        gameObject.SetActive(true);
    }
}
