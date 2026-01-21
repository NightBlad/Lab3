using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifecycleLogger : MonoBehaviour
{
    private void Awake() => Debug.Log("1. Awake");

    private void OnEnable() => Debug.Log("2. OnEnable");

    private void Start() => Debug.Log("3. Start");

    private void FixedUpdate()
    {
        // Chú ý: Chạy theo chu kỳ vật lý (mặc định 0.02s)
        // Debug.Log("FixedUpdate"); 
    }

    private void Update()
    {
        // Debug.Log("Update"); // Cẩn thận log spam console
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Update: Space pressed");
        }
    }

    private void LateUpdate()
    {
        // Debug.Log("LateUpdate");
    }

    private void OnDisable() => Debug.Log("4. OnDisable");

    private void OnDestroy() => Debug.Log("5. OnDestroy");
}
