using UnityEngine;

// A coin that spins and gives points when the player touches it.
public class Coin : MonoBehaviour
{
    [SerializeField] int value = 1;            // Points this coin gives
    [SerializeField] float spinSpeed = 90f;    // Degrees per second

    void Update()
    {
        // Spin around the world's vertical axis (like the Spinner in L2_2)
        transform.Rotate(0, spinSpeed * Time.deltaTime, 0, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;   // Only the player can collect coins

        // Add the points to the score (L2_3)
        ScoreBoardManager scoreBoard = FindAnyObjectByType<ScoreBoardManager>();
        if (scoreBoard) scoreBoard.IncreaseScore(value);

        Destroy(gameObject);   // The coin disappears
    }
}