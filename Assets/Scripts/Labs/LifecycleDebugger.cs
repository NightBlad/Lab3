using UnityEngine;

namespace Labs
{
    public class LifecycleDebugger : MonoBehaviour
    {
        private void Awake()
        {
            Debug.Log($"<color=green>[{gameObject.name}] Awake called.</color>");
        }

        private void OnEnable()
        {
            Debug.Log($"<color=cyan>[{gameObject.name}] OnEnable called.</color>");
        }

        private void Start()
        {
            Debug.Log($"<color=blue>[{gameObject.name}] Start called.</color>");
        }

        private void FixedUpdate()
        {
            // Uncomment to see Physics updates (defaults to 50 times/sec)
            // Debug.Log($"[{gameObject.name}] FixedUpdate called.");
        }

        private void Update()
        {
            // Debug.Log($"[{gameObject.name}] Update called.");
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Debug.Log($"<color=yellow>[{gameObject.name}] Update: Space key pressed.</color>");
            }
        }

        private void LateUpdate()
        {
            // Debug.Log($"[{gameObject.name}] LateUpdate called.");
        }

        private void OnDisable()
        {
            Debug.Log($"<color=orange>[{gameObject.name}] OnDisable called.</color>");
        }

        private void OnDestroy()
        {
            Debug.Log($"<color=red>[{gameObject.name}] OnDestroy called.</color>");
        }
    }
}
