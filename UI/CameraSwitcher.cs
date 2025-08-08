using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Camera pilotCamera;

    private bool isMainCameraActive = true;

    private void Start()
    {
        mainCamera.gameObject.SetActive(isMainCameraActive);
        pilotCamera.gameObject.SetActive(!isMainCameraActive);
    }

    public void SwitchCamera()
    {
        // Toggle camera states
        isMainCameraActive = !isMainCameraActive;

        mainCamera.gameObject.SetActive(isMainCameraActive);
        pilotCamera.gameObject.SetActive(!isMainCameraActive);
    }

    public void PilotCamera()
    {
        mainCamera.gameObject.SetActive(false);
        isMainCameraActive = false;
        pilotCamera.gameObject.SetActive(true);
    }

    public void MapCamera()
    {
        pilotCamera.gameObject.SetActive(false);
        mainCamera.gameObject.SetActive(true);
        isMainCameraActive = true;
    }
}