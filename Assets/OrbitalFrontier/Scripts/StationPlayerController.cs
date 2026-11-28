using TMPro;
using UnityEngine;

namespace OrbitalFrontier
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class StationPlayerController : MonoBehaviour
    {
        public Camera playerCamera;
        public TMP_Text promptText;
        public float walkSpeed = 4.5f;
        public float runSpeed = 7f;
        public float lookSensitivity = 2f;
        public float interactionDistance = 4f;
        public float gravity = -19.62f;
        public float jumpHeight = 1.1f;

        CharacterController controller;
        float verticalVelocity;
        float pitch;
        InteractableTerminal target;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>();
            AudioListener ownListener = playerCamera != null ? playerCamera.GetComponent<AudioListener>() : null;
            foreach (AudioListener listener in FindObjectsOfType<AudioListener>())
                if (listener != ownListener) listener.enabled = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                bool locked = Cursor.lockState == CursorLockMode.Locked;
                Cursor.lockState = locked ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = locked;
            }
            if (Cursor.lockState != CursorLockMode.Locked) return;

            transform.Rotate(Vector3.up, Input.GetAxis("Mouse X") * lookSensitivity);
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * lookSensitivity, -80f, 80f);
            playerCamera.transform.localEulerAngles = new Vector3(pitch, 0, 0);

            Vector3 move = transform.right * Input.GetAxisRaw("Horizontal") + transform.forward * Input.GetAxisRaw("Vertical");
            move = Vector3.ClampMagnitude(move, 1f);
            if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
            if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space)) verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            verticalVelocity += gravity * Time.deltaTime;
            move = move * (Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed) + Vector3.up * verticalVelocity;
            controller.Move(move * Time.deltaTime);

            target = null;
            RaycastHit hit;
            if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, interactionDistance))
                target = hit.collider.GetComponentInParent<InteractableTerminal>();
            if (promptText != null) promptText.text = target != null ? target.Prompt : "";
            if (target == null) return;
            if (target.launchControl ? Input.GetKeyDown(KeyCode.F) : Input.GetKeyDown(KeyCode.E)) target.Activate();
        }
    }
}
