using UnityEngine;

public class AutoMover : MonoBehaviour
{
    public float speed = 2f;
    private Transform playerTransform;
    private Vector3 direction;

    void Start()
    {
        playerTransform = GameObject.FindWithTag("Player").transform;
        // Direction aléatoire au départ
        direction = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;
    }

    void Update()
    {
        // Se déplace vers le joueur
        transform.position = Vector3.MoveTowards(
            transform.position,
            playerTransform.position,
            speed * Time.deltaTime
        );
    }
}