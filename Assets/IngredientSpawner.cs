using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IngredientSpawner : MonoBehaviour
{
    public List<IngredientItem> ingredients;

    public void SpawnIngredient()
    {
        IngredientItem currentIngredient = ingredients[Random.Range(0, ingredients.Count)];
        float spawnPointX = Random.Range(-1f, 1f);
        float spawnPointY = 5f;
        float spawnPointZ = Random.Range(0.8f,1.3f);

        Vector3 spawnPosition = new Vector3(spawnPointX, spawnPointY, spawnPointZ);

        Instantiate(currentIngredient, spawnPosition, Quaternion.identity);
    }
   
   // Update is called once per frame
    void Start()
    {
        Physics.gravity = new Vector3(0, -2f, 0);
        StartCoroutine(DropIngredient());
    }

    IEnumerator DropIngredient()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            SpawnIngredient();
        }
    }
}
