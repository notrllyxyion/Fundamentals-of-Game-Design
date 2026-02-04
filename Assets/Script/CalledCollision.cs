using UnityEditor.IMGUI.Controls;
using UnityEngine;

public class CalledCollision : MonoBehaviour
{
    //Collision Property
    //OnCollisionEnter is called when this collider/rigidbody has begun touching another rigidbody/collider.
    [SerializeField] private Material obstacleMaterial;
    [SerializeField] private Color matColor;
    #region OnCollision Function;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("obstacle"))
        {
            MeshRenderer rend = collision.gameObject.GetComponent<MeshRenderer>();
            obstacleMaterial = rend.material;
            matColor = obstacleMaterial.color;

            obstacleMaterial.color = Color.beige;
        }
    }
    private void OnCollisionStay(Collision collision)
    {
        if(collision.gameObject.CompareTag("obstacle"))
        {
           transform.localScale -= new Vector3(0.03f, 0.03f, 0.03f);
        }
        else
        {
            transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("obstacle"))
        {
            MeshRenderer rend = collision.gameObject.GetComponent<MeshRenderer>();
            rend.material.color = matColor;
        }
    }
}
#endregion