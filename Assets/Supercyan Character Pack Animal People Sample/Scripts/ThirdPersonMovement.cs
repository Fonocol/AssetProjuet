using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonMovement : MonoBehaviour
{
    [Header("Vitesse et Rotation")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float rotationSpeed = 12f; 

    [Header("Saut et Gravité")]
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -15f;

    [Header("Animation (Optionnel)")]
    [SerializeField] private Animator animator;

    private static readonly int IsWalking = Animator.StringToHash("IsWalking");

    private CharacterController controller;
    private Vector3 verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

       
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void Update()
    {
        MoveAndRotate();
        ApplyGravityAndJump();
    }

    private void MoveAndRotate()
    {
        
        float inputX = 0f;
        float inputZ = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.zKey.isPressed || Keyboard.current.upArrowKey.isPressed) inputZ += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) inputZ -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) inputX += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.qKey.isPressed || Keyboard.current.leftArrowKey.isPressed) inputX -= 1f;
        }

        
        Vector3 moveDirection = new Vector3(inputX, 0f, inputZ).normalized;
        animator.SetBool(IsWalking, moveDirection.sqrMagnitude > 0.00001f);

     
        if (moveDirection.magnitude >= 0.1f)
        {
            // Calcul de l'angle cible vers lequel le personnage doit regarder
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

            // Rotation fluide (Slerp) au lieu d'un retournement brutal
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // Avancer dans la direction choisie
            controller.Move(moveDirection * moveSpeed * Time.deltaTime);
        }

        // 3. Envoyer la vitesse à l'Animator (si tu as des animations de marche/course)
        if (animator != null)
        {
            animator.SetFloat("Speed", moveDirection.magnitude);
        }
    }

    private void ApplyGravityAndJump()
    {
        // Si le personnage touche le sol, on réinitialise la chute
        if (controller.isGrounded && verticalVelocity.y < 0f)
        {
            verticalVelocity.y = -0.5f;
        }

        // Saut avec la barre Espace
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && controller.isGrounded)
        {
            // Formule physique exacte pour atteindre jumpHeight
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Application continue de la gravité
        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);
    }
}