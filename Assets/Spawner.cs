using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject fallingObjectPrefab;
    public GameObject extraPointsPrefab;
    float spawnInterval = 1f;

    float eptimer = 0f;

    float timer = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void SpawnFallingObject()
    {
        float xPos = Random.Range(-8f, 8f);
        Vector3 spawnPos = new Vector3(xPos, transform.position.y, 0f);
        Instantiate(fallingObjectPrefab, spawnPos, Quaternion.identity);
    }

    void SpawnExtraPoints()
    {
        float xPos = Random.Range(-8f, 8f);
        Vector3 spawnPos = new Vector3(xPos, transform.position.y, 0f);
        Instantiate(extraPointsPrefab, spawnPos, Quaternion.identity);
    }
    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        eptimer += Time.deltaTime;
        if(timer >= spawnInterval)
        {
            SpawnFallingObject();
            timer = 0f;
        }
        
        if(eptimer >= 15f)
        {
            SpawnExtraPoints();
            eptimer = 0f;
        }
    }
}
