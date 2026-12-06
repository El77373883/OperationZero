using UnityEngine;

namespace OperationZero
{
    public enum CameraMode { ThirdPerson, FirstPerson }

    public class CameraModeSwitcher : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Transform thirdPersonAnchor;
        [SerializeField] private Transform firstPersonAnchor;
        [SerializeField] private CameraMode currentMode = CameraMode.ThirdPerson;

        public CameraMode CurrentMode => currentMode;

        private void LateUpdate()
        {
            Transform target = currentMode == CameraMode.ThirdPerson ? thirdPersonAnchor : firstPersonAnchor;
            if (playerCamera != null && target != null)
            {
                playerCamera.transform.SetPositionAndRotation(target.position, target.rotation);
            }
        }

        public void ToggleCamera()
        {
            SetCameraMode(currentMode == CameraMode.ThirdPerson
                ? CameraMode.FirstPerson : CameraMode.ThirdPerson);
        }

        public void SetCameraMode(CameraMode mode) => currentMode = mode;
    }
}
