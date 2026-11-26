using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Movement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] public float walkspeed = 2f;
    [SerializeField] public float sprintspeed = 4f;

    [Header("Jump")]
    [SerializeField] private float jumphight = 2f;
    [SerializeField] public float gravity = -20f;

    [Header("Crouch")]
    [SerializeField] private float crouchspeed = 1f;

    [Header("Stamina settings")]
    [SerializeField] public Slider staminaslider;
    [SerializeField] public float maxstamina = 100f;
    [SerializeField] private float staminadrainrate = 25f;
    [SerializeField] private float staminahealrate = 15f;

    private CharacterController charactercontroller;
    private Vector2 moveinput;
    private float verticalvelocity;

    private bool sprintheld;
    private bool isCrouching;
    private float standheight;
    private Vector3 standcenter;

    private float currentstamina;
    private void Awake()
    {
        charactercontroller = GetComponent<CharacterController>();

        standheight = charactercontroller.height;
        standcenter = charactercontroller.center;
    }
    private void Start()
    {
        currentstamina = maxstamina;

        if (staminaslider != null)
        {
            staminaslider.maxValue = maxstamina;
            staminaslider.value = maxstamina;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null)
        {
            sprintheld = Keyboard.current.leftShiftKey.isPressed;
        }
        Move();
        ApplyGravity();
        Stamina();
    }
    public void OnMove(InputValue value)
    {
        moveinput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            Jump();
        }
    }
    public void OnSprint(InputValue value)
    {
        sprintheld = value.isPressed;
    }
    public void OnCrouch(InputValue value)
    {
        if (value.isPressed)
        {
            Crouch();
        }
    }

    private void Move()
    {
        Vector3 direction = transform.forward * moveinput.y + transform.right * moveinput.x;
        direction = Vector3.ClampMagnitude(direction, 1f);

        float speed;
        if (isCrouching)
        {
            speed = crouchspeed;
        }
        else if (sprintheld && currentstamina > 0f)
        {
            speed = sprintspeed;
        }
        else
        {
            speed = walkspeed;
        }
        charactercontroller.Move(direction * speed * Time.deltaTime);
    }

    private void Jump()
    {
        if (!charactercontroller.isGrounded)
        {
            return;
        }
        if (isCrouching)
        {
            return;
        }
        verticalvelocity = Mathf.Sqrt(jumphight * -2f * gravity);
    }
    private void Crouch()
    {
        isCrouching = !isCrouching;
        if (isCrouching)
        {
            float crouchheight = standheight * 0.6f;
            charactercontroller.height = crouchheight;

            Vector3 center = standcenter;
            center.y -= (standheight - crouchheight) / 2f;

            charactercontroller.center = center;
        }
        else
        {
            charactercontroller.height = standheight;
            charactercontroller.center = standcenter;
        }
    }

    private void ApplyGravity()
    {
        if (charactercontroller.isGrounded && verticalvelocity < 0f)
        {
            verticalvelocity = -2f;
        }
        verticalvelocity += gravity * Time.deltaTime;

        charactercontroller.Move(Vector3.up * verticalvelocity * Time.deltaTime);
    }
    public bool Iscrouching()
    {
        return isCrouching;
    }

    private void Stamina()
    {
        bool ismoving = moveinput.sqrMagnitude > 0f;

        if (sprintheld && ismoving && currentstamina > 0f)
        {
            currentstamina -= staminadrainrate * Time.deltaTime;
            if (currentstamina < 0f) { currentstamina = 0f; }
        }
        else if (currentstamina < maxstamina)
        {
            currentstamina += staminahealrate * Time.deltaTime;
            if (currentstamina > maxstamina) { currentstamina = maxstamina; }
        }

        if (staminaslider != null)
        {
            staminaslider.value = currentstamina;
        }
    }
    public void Resetstamina(Slider slider= null)
    {
        if (    slider != null)
        {
            staminaslider = slider; 
        }
        currentstamina = maxstamina;
        if (staminaslider != null)
        {
            staminaslider.maxValue = maxstamina;
            staminaslider.value = currentstamina;
        }
    }
}
