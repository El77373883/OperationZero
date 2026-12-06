using UnityEngine;

namespace OperationZero
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 4.2f;
        [SerializeField] private float runSpeed = 6.5f;
        [SerializeField] private float jumpHeight = 1.1f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private Transform cameraTransform;

        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector2 moveInput;
        private bool sprinting;
        private bool jumpRequested;

        private void Awake() => controller = GetComponent<CharacterController>();

        // Conecta estos métodos a controles UI táctiles.
        public void SetMoveInput(Vector2 input) => moveInput = Vector2.ClampMagnitude(input, 1f);
        public void SetSprinting(bool value) => sprinting = value;
        public void RequestJump() => jumpRequested = true;

        private void Update()
        {
            Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
            Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;
            forward.y = 0f; right.y = 0f;
            forward.Normalize(); right.Normalize();

            Vector3 move = forward * moveInput.y + right * moveInput.x;
            controller.Move(move * (sprinting ? runSpeed : walkSpeed) * Time.deltaTime);

            if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
            if (jumpRequested && controller.isGrounded)
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpRequested = false;

            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);

            if (move.sqrMagnitude > 0.01f)
            {
                Quaternion target = Quaternion.LookRotation(move);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, 12f * Time.deltaTime);
            }
        }
    }
}
