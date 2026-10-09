using UnityEngine;

public class PlatformSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject[] firstSetPlatforms;
    [SerializeField] private GameObject[] secondSetPlatforms;

    [SerializeField] private float switchInterval = 5f; // Time interval to switch platforms
    private float timer;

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

    private void SetActivePlatforms(GameObject[] platforms, bool isActive)
    {
        foreach (var platform in platforms)
        {
            platform.SetActive(isActive);
        }
    }
}
