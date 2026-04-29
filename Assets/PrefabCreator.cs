using System.Collections;
using System.Collections.Generic;
/*
using UnityEngine;
using UnityEngine.XR.ARFoundation;
public class PrefabCreator : MonoBehaviour
{
    [SerializeField] private GameObject dragonPrefab;
    [SerializeField] private Vector3 prefabOffset;

    private GameObject dragon;
    private ARTrackedImageManager aRTrackedImageManager;

    private void OnEnable()
    {
        aRTrackedImageManager = gameObject.GetComponent<ARTrackedImageManager>();
        aRTrackedImageManager.trackedImagesChanged += OnImageChanged;
    }
    
    private void OnImageChanged(ARTrackedImagesChangedEventArgs obj)
    {
        foreach (ARTrackedImage image in obj.added)
        {
            dragon = Instantiate(dragonPrefab, image.transform);
            dragon.transform.position += prefabOffset;
        }
    }
}
*/
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using TMPro;

public class PrefabCreator : MonoBehaviour
{
    [SerializeField] private GameObject dragonPrefab;
    [SerializeField] private GameObject mealPrefab;
    [SerializeField] private Vector3 prefabOffset;
    [SerializeField] private float mealSpawnRadius = 0.2f;
    [SerializeField] private TextMeshProUGUI scoreText; // drag UI text here

    private ARTrackedImageManager arTrackedImageManager;
    private Transform trackedImageTransform;
    private int score = 0;

    private void OnEnable()
    {
        arTrackedImageManager = GetComponent<ARTrackedImageManager>();
        arTrackedImageManager.trackedImagesChanged += OnImageChanged;
    }

    private void OnDisable()
    {
        arTrackedImageManager.trackedImagesChanged -= OnImageChanged;
    }

    private void OnImageChanged(ARTrackedImagesChangedEventArgs obj)
    {
        foreach (ARTrackedImage image in obj.added)
        {
            trackedImageTransform = image.transform;

            GameObject dragon = Instantiate(dragonPrefab, image.transform);
            dragon.transform.position += prefabOffset;
            dragon.tag = "Dragon";

            score = 0;
            UpdateScoreUI();
            SpawnMeal();
        }
    }

    public void SpawnMeal()
    {
        if (trackedImageTransform == null) return;

        score++;
        UpdateScoreUI();

        Vector2 random2D = Random.insideUnitCircle.normalized * mealSpawnRadius;
        Vector3 spawnPos = trackedImageTransform.position
                         + new Vector3(random2D.x, 0f, random2D.y);

        GameObject meal = Instantiate(mealPrefab, spawnPos,
                                      Quaternion.identity,
                                      trackedImageTransform);
        meal.GetComponent<MealPickup>().Setup(this);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + (score - 1); // -1 because first spawn isn't a point
    }
}