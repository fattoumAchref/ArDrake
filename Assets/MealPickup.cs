using UnityEngine;

public class MealPickup : MonoBehaviour
{
    private PrefabCreator spawner;
    private bool eaten = false;

    public void Setup(PrefabCreator prefabCreator)
    {
        spawner = prefabCreator;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (eaten) return;

        if (other.CompareTag("Dragon"))
        {
            eaten = true;
            GameManage.Instance.AddScore(); // score via GameManager
            Destroy(gameObject);
            spawner.SpawnMeal();
        }
    }
}