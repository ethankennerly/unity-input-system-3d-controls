using UnityEngine;
using UnityEngine.InputSystem;

namespace EthanKennerly.InputSystem3DControls
{
    [DisallowMultipleComponent]
    public class PerspectiveInputController : MonoBehaviour
    {
        [Header("Movement")]
        [Tooltip("Units moved per second for forward/back and strafe.")]
        [SerializeField] private float _moveSpeedUnitsPerSecond = 5f;

        [Tooltip("Degrees rotated per second around the Y axis.")]
        [SerializeField] private float _turnSpeedDegreesPerSecond = 64f;

        [Header("Input (New Input System)")]
        [Tooltip("Vector2: X = strafe (Q/E), Y = forward/back (W/S).")]
        [SerializeField] private InputActionReference _moveAction;

        [Tooltip("Float axis: negative = left (A), positive = right (D).")]
        [SerializeField] private InputActionReference _turnAction;

        private void OnEnable()
        {
#if !ENABLE_INPUT_SYSTEM
        Debug.LogWarning(
            $"{nameof(PerspectiveKeyboardController)} requires the New Input System. " +
            "Enable it in Project Settings → Player → Active Input Handling.",
            this
        );
#endif

            EnableInputAsset(_moveAction);
            EnableInputAsset(_turnAction);
            EnableInputActions();
        }

        private void OnDisable()
        {
            DisableInputActions();
            DisableInputAsset(_turnAction);
            DisableInputAsset(_moveAction);
        }

        private void Update()
        {
            Vector2 moveInput = ReadMoveInput();
            float turnInput = ReadTurnInput();

            ApplyYawRotation(turnInput);
            ApplyLocalTranslation(moveInput);
        }

        private void EnableInputAsset(InputActionReference actionRef)
        {
            if (actionRef == null)
            {
                return;
            }

            var asset = actionRef.asset;
            if (asset != null && !asset.enabled)
            {
                asset.Enable();
            }
        }

        private void DisableInputAsset(InputActionReference actionRef)
        {
            if (actionRef == null)
            {
                return;
            }

            var asset = actionRef.asset;
            if (asset != null && asset.enabled)
            {
                asset.Disable();
            }
        }

        private void EnableInputActions()
        {
            if (_moveAction != null && _moveAction.action != null)
            {
                _moveAction.action.Enable();
            }

            if (_turnAction != null && _turnAction.action != null)
            {
                _turnAction.action.Enable();
            }
        }

        private void DisableInputActions()
        {
            if (_moveAction != null && _moveAction.action != null)
            {
                _moveAction.action.Disable();
            }

            if (_turnAction != null && _turnAction.action != null)
            {
                _turnAction.action.Disable();
            }
        }

        private Vector2 ReadMoveInput()
        {
            if (_moveAction != null && _moveAction.action != null)
            {
                return _moveAction.action.ReadValue<Vector2>();
            }
            else
            {
                return Vector2.zero;
            }
        }

        private float ReadTurnInput()
        {
            if (_turnAction != null && _turnAction.action != null)
            {
                return _turnAction.action.ReadValue<float>();
            }
            else
            {
                return 0f;
            }
        }

        private void ApplyYawRotation(float turnInput)
        {
            if (Mathf.Approximately(turnInput, 0f))
            {
                return;
            }

            float degrees = turnInput * _turnSpeedDegreesPerSecond * Time.deltaTime;
            transform.Rotate(0f, degrees, 0f, Space.Self);
        }

        private void ApplyLocalTranslation(Vector2 moveInput)
        {
            if (moveInput.sqrMagnitude <= 0f)
            {
                return;
            }

            Vector3 localMove =
                (transform.forward * moveInput.y) +
                (transform.right * moveInput.x);

            transform.position += localMove * _moveSpeedUnitsPerSecond * Time.deltaTime;
        }
    }
}