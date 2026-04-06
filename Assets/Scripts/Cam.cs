using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Cam : MonoBehaviour
{
    float x, y;
    public float cameraSpeed = 0.2f;
    public Camera Camera;

    void Update()
        
    {
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");
    
        if(x > 0) transform.position = new Vector3(transform.position.x + cameraSpeed, transform.position.y, transform.position.z);
        if(x < 0) transform.position = new Vector3(transform.position.x - cameraSpeed, transform.position.y, transform.position.z);
        if(y > 0) transform.position = new Vector3(transform.position.x, transform.position.y + cameraSpeed, transform.position.z);
        if(y < 0) transform.position = new Vector3(transform.position.x, transform.position.y - cameraSpeed, transform.position.z);

        if (Input.mouseScrollDelta.y < 0.0f)
            Camera.orthographicSize = Camera.orthographicSize + 0.2f;
        if (Input.mouseScrollDelta.y > 0.0f)
            Camera.orthographicSize = Camera.orthographicSize - 0.2f;
        if(Camera.orthographicSize > 53f) Camera.orthographicSize = 53f;

        if(Input.GetKeyDown(KeyCode.Escape)) 
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        if(Input.GetKeyUp(KeyCode.Z)) Application.Quit();
    }
}
