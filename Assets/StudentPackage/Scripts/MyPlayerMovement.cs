using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NetworkStudy.Student
{
    public class MyPlayerMovement : NetworkBehaviour
    {
        [Tooltip("초당 이동 속도(월드 유닛).")]
        [SerializeField]
        private float m_MoveSpeed = 5f;
        private float m_SprintSpeed = 10f;

        private Rigidbody rb;

        [Tooltip("초당 회전 속도(도).")]
        [SerializeField]
        private float m_RotateSpeed = 120f;

        public override void OnNetworkSpawn()
        {
            if (IsOwner)
            {
                Debug.Log($"[MyPlayerMovement] 내 플레이어 스폰 {OwnerClientId}");
            }
        }

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            if (!IsOwner)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            float move = 0f;
            float turn = 0f;

            if (keyboard.wKey.isPressed)
            {
                move += 1f;
            }
            if (keyboard.sKey.isPressed)
            {
                move += -1f;
            }
            if (keyboard.dKey.isPressed)
            {
                turn += 1f;
            }
            if (keyboard.aKey.isPressed)
            {
                turn += -1f;
            }

            if (keyboard.shiftKey.isPressed)
            {
                transform.Translate(0f, 0f, move * m_SprintSpeed * Time.deltaTime);
            }
            else
            {
                transform.Translate(0f, 0f, move * m_MoveSpeed * Time.deltaTime);
            }

            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                Jump();
            }

            transform.Rotate(0f, turn * m_RotateSpeed * Time.deltaTime, 0f);

            if (transform.position.y < 0)
            {
                rb.useGravity = false;
                var velocity = rb.linearVelocity;
                rb.linearVelocity = new Vector3(velocity.x, 0, velocity.z);
            }
        }

        private void Jump()
        {
            float jump = Mathf.Lerp(0, 3, 0.8f);
            transform.Translate(0, jump, 0);
            rb.useGravity = true;
        }
    }
}
