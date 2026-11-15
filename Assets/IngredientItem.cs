using UnityEngine;

public class IngredientItem : MonoBehaviour
{
    public string ingredientName;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            Destroy(gameObject);
        }
    }
}