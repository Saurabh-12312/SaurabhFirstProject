using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] private bool isObstacle = true;
    [SerializeField] private bool isCoin = false;
    [SerializeField] private bool isPowerUp = false;
    [SerializeField] private int coinValue = 10;
    
    private bool hasCollided = false;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (isObstacle && !hasCollided)
            {
                hasCollided = true;
                GameManager.Instance.OnPlayerCollision();
            }
            else if (isCoin)
            {
                GameManager.Instance.AddCoins(coinValue);
                Destroy(gameObject);
            }
            else if (isPowerUp)
            {
                // Power-up logic (to be implemented)
                Destroy(gameObject);
            }
        }
    }
}
