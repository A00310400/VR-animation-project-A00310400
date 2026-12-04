using StarterAssets;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ragdoll : MonoBehaviour
{
    public GameObject[] joints;
    public Animator anim;
    public CharacterController control0;
    public ThirdPersonController control1;
    private Boolean control_off = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (GameObject joint in joints)
        {
            joint.GetComponent<Rigidbody>().isKinematic = true;
        }
    }

    private void Update()
    {
        if (control_off)
        {
            control0.enabled = false;
            control1.enabled = false;
            anim.enabled = false;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Ragdoll();
        }
    }
    // Update is called once per frame
    void Ragdoll()
    {
        anim.enabled = false;
        control_off = true;

        foreach (GameObject joint in joints)
        {
            joint.GetComponent<Rigidbody>().isKinematic = false;
        }
    }
}
