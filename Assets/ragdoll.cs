using StarterAssets;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class ragdoll : MonoBehaviour
{
    public Button RagdollButton;

    public GameObject[] bones;
    public Animator anim;
    public CharacterController control0;
    public ThirdPersonController control1;
    private Boolean control_off = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


        control0 = GetComponent<CharacterController>();
        control1 = GetComponent<ThirdPersonController>();
        anim = GetComponent<Animator>();
    }

    private void Update()
    {

        if (Input.GetButtonDown("Ragdoll"))
        {
            Ragdoll();
        }

        if (control_off)
        {
            control0.enabled = false;
            control1.enabled = false;
            anim.enabled = false;
        }
    }
    // Update is called once per frame
    public void Ragdoll()
    {
        control_off = true;

        foreach (GameObject bone in bones)
        {
            bone.GetComponent<Rigidbody>().isKinematic = false;
        }
    }

}
