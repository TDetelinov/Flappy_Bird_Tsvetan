using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnRate = 2f; // Tiempo en segundos entre cada tubo
    private float timer = 0f;
    public float heightOffset = 2.5f; // Cuánto puede variar la altura hacia arriba y abajo

    void Start()
    {
        // Instanciamos el primer tubo nada más empezar
        SpawnPipe();
    }

    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            SpawnPipe();
            timer = 0f; // Reiniciamos el temporizador
        }
    }

    void SpawnPipe()
    {
        // Calculamos un punto aleatorio en el eje Y
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;
        float randomY = Random.Range(lowestPoint, highestPoint);

        // Creamos el tubo en la posición X del Spawner, pero con la Y aleatoria
        Instantiate(pipePrefab, new Vector3(transform.position.x, randomY, 0), transform.rotation);
    }
}