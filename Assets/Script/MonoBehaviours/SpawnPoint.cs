using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public GameObject prefabToSpawn;

    public float repeatInterval;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(repeatInterval > 0){
            InvokeRepeating("SpawnObject", 0.0f, repeatInterval);
        }
    }

    public GameObject SpawnObject(){
        if(prefabToSpawn != null){
            return Instantiate(prefabToSpawn, transform.position, Quaternion.identity);
        }
        return null;
    }
}
