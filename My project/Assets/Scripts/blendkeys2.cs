using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlendShapeExample2 : MonoBehaviour
{
    int blendShapeCount;
    SkinnedMeshRenderer skinnedMeshRenderer;
    Mesh skinnedMesh;
    float blendOne = 0f;
    float blendTwo = 0f;
    float blendThree= 0f;
    float blendSpeed = 1f;

    void Awake ()
    {
        skinnedMeshRenderer = GetComponent<SkinnedMeshRenderer> ();
        skinnedMesh = GetComponent<SkinnedMeshRenderer> ().sharedMesh;
    }

    void Start ()
    {
        blendShapeCount = skinnedMesh.blendShapeCount; 
    }

    void Update ()
    {
        if (Input.GetKey("q")){
            skinnedMeshRenderer.SetBlendShapeWeight(0 , blendOne);
            blendOne += blendSpeed;
        }
        if (Input.GetKey("w")){
            skinnedMeshRenderer.SetBlendShapeWeight(0 , blendOne);
            blendOne -= blendSpeed;
        }
        if (Input.GetKey("a")){
            skinnedMeshRenderer.SetBlendShapeWeight(1 , blendTwo);
            blendTwo += blendSpeed;
        }
        if (Input.GetKey("s")){
            skinnedMeshRenderer.SetBlendShapeWeight(1 , blendTwo);
            blendTwo -= blendSpeed;
        }
        if (Input.GetKey("z")){
            skinnedMeshRenderer.SetBlendShapeWeight(2 , blendThree);
            blendThree += blendSpeed;
        }
        if (Input.GetKey("x")){
            skinnedMeshRenderer.SetBlendShapeWeight(2 , blendThree);
            blendThree -= blendSpeed;
        }
        
    }



    
}