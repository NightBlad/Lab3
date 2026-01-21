using UnityEngine;

namespace Labs
{
    public class VectorMovement : MonoBehaviour
    {
        public float speed = 5f;
        public bool normalizeVector = true;

        private Vector3 inputVector;
        private Vector3 movementVector;

        void Update()
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");

            // 1. Raw Input Vector
            inputVector = new Vector3(h, 0, v);

            // 2. Normalize Logic
            if (normalizeVector && inputVector.magnitude > 1)
            {
                movementVector = inputVector.normalized;
            }
            else
            {
                movementVector = inputVector;
            }

            // 3. Move
            transform.Translate(movementVector * speed * Time.deltaTime);

            // Debug info
            if (inputVector.magnitude > 0)
            {
                Debug.Log($"Input Magnitude: {inputVector.magnitude:F2} | Movement Magnitude: {movementVector.magnitude:F2}");
            }
        }

        private void OnDrawGizmos()
        {
            // Draw movement direction
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(transform.position, movementVector * 2);

            // Draw forward direction
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(transform.position, transform.forward);
        }
    }
}
