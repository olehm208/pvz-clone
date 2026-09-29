using UnityEngine;

public class GameOverZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(other.name);
        if (other.GetComponent<Zombies>() != null)
        {
            GameManager.Instance.TriggerGameOver();
        }
        if (other.GetComponent<Projectile>() != null)
        {
            Destroy(other.gameObject);
        }
    }
}