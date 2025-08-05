using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private Rigidbody targerRb;
    private int minSpeed = 12;
    private int maxSpeed = 16;
    private int xRange = 4;
    private int ySpawnPos = -4;
    private float maxTorque = 5;

    private GameManager gameManager;

    public int pointValue;
    public ParticleSystem explosionParticle;
    void Start()
    { 
        targerRb = GetComponent<Rigidbody>();

        targerRb.AddForce(RandomForce(), ForceMode.Impulse);
        targerRb.AddTorque(RandomTorque3(), ForceMode.Impulse);

        transform.position = new Vector3(Random.Range(-xRange, xRange), ySpawnPos);

        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    void Update()
    {

    }

    private Vector3 RandomForce()
    {
        return Vector3.up * Random.Range(minSpeed, maxSpeed);
    }
    private Vector3 RandomTorque3()
    {
        float x = Random.Range(-maxTorque, maxTorque);
        float y = Random.Range(-maxTorque, maxTorque);
        float z = Random.Range(-maxTorque, maxTorque);
        return new Vector3(x, y, z);
    }

    private void OnMouseDown()
    {
        if (!gameManager.isGameActive) return;

        if (CompareTag("Bad"))
        {
            gameManager.GameOver();
        }
        else
        {
            Destroy(gameObject);
            Instantiate(explosionParticle, transform.position, explosionParticle.transform.rotation);
            gameManager.UpdateScore(pointValue);
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        // реагируем только на столкновение с границей
        if (other.CompareTag("KillZone"))
        {
            // уничтожаем себя
            Destroy(gameObject);

            // если это не «плохой» объект, то игра окончена
            if (!CompareTag("Bad"))
            {
                gameManager.GameOver();
            }
        }
        // ВСЕ остальные столкновения (включая Bad–Bad) игнорируем
    }





}
