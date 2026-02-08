using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Enemy : MonoBehaviour
{

    private SpriteRenderer sr;
    [SerializeField] private float timer;
    public float redDuration;
    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
       timer -= Time.deltaTime;

       if(timer < 0 && sr.color != Color.white)
        {
            sr.color = Color.white;
            Debug.Log("Enemy took damage ");
        }
    }

    public void TakeDamage()
    {
        sr.color = Color.red;
        timer = redDuration;

    }
    private void ResetColor()
    {
        sr.color = Color.white;
    }
}
