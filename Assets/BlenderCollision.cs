using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BlenderCollision : MonoBehaviour
{

    private List<string> currentOrder = new List<string>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentOrder.Add("Strawberry");
        currentOrder.Add("Milk");
        currentOrder.Add("WhippedCream");
    }

    private void OnTriggerEnter(Collider other)
    {
        IngredientItem item = other.GetComponentInParent<IngredientItem>();
        if (item != null)
        {
            if (currentOrder.Contains(item.ingredientName))
            {
                FindAnyObjectByType<ScoreManager>().IncreaseScore();
                Destroy(other.gameObject);
                return;
            }
            else
            {
                FindAnyObjectByType<ScoreManager>().DecreaseScore();
                Destroy(other.gameObject);
            }

        }
    }
}
