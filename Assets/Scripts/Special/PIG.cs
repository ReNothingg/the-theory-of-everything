using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PIG : MonoBehaviour
{
    public Rigidbody2D[] bones;
    public float[] restRotations;
    public float[] forces;

    public GameObject eyes;

    void Update()
    {
        for(int i = 0; i < bones.Length; i++)
        {
            ActivateMuscle(bones[i], restRotations[i], forces[i], i);
        }

        eyesPig();
    }

    public void ActivateMuscle(Rigidbody2D bone, float restRotation, float force, int x)
    {
        bone.MoveRotation(Mathf.LerpAngle(bone.rotation, restRotation, force * Time.deltaTime));
    }

    public void eyesPig()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        float posX = mousePos.x - transform.position.x;
        float posY = mousePos.y - transform.position.y;

        eyes.transform.localPosition = new Vector2(Mathf.Clamp(posX/Vector2.Distance(Vector2.zero, mousePos), -0.05f, 0.05f), Mathf.Clamp(posY/Vector2.Distance(Vector2.zero, mousePos), -0.05f, 0.05f));
    }
}
