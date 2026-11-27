using System.Collections.Generic;
using UnityEngine;

public class PlatformSwitcher : MonoBehaviour
{
    [SerializeField] private List<GameObject> firstSetPlatforms;
    [SerializeField] private List<GameObject> secondSetPlatforms;

    [SerializeField] private float switchInterval = 5f; // Time interval to switch platforms
    private float timer;

    private void Awake()
    {
        GetChildPlatforms();
    }
    private void Start()
    {
        // Activate the first set of platforms and deactivate the second set at the start
        SetActivePlatforms(firstSetPlatforms, true);
        SetActivePlatforms(secondSetPlatforms, false);
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= switchInterval)
        {
            // Switch the active platforms
            bool isFirstSetActive = firstSetPlatforms[0].activeSelf;
            SetActivePlatforms(firstSetPlatforms, !isFirstSetActive);
            SetActivePlatforms(secondSetPlatforms, isFirstSetActive);
            // Reset the timer
            timer = 0f;
        }
    }

    //gets all the child platforms of the gameobject and adds them to the firstSetPlatforms and secondSetPlatforms arrays
    private void GetChildPlatforms()
    {
        foreach (Transform child in transform)
        {
            if (child.CompareTag("firstSetPlatforms"))
            {
                firstSetPlatforms.Add(child.gameObject);
            }
            else if (child.CompareTag("secondSetPlatforms"))
            {
                secondSetPlatforms.Add(child.gameObject);
            }
        }
    }

    private void SetActivePlatforms(List<GameObject> platforms, bool isActive)
    {
        foreach (var platform in platforms)
        {
            platform.SetActive(isActive);
        }
    }
}
