using System.Collections;
using UnityEngine;

public class SkeletonController : MonoBehaviour
{
    public static SkeletonController Instance;

    [SerializeField] private float speed = 0.5f;

    [Header("Animation Durations")]
    [SerializeField] private float tauntDuration = 2.0f;
    [SerializeField] private float attackDuration = 1.2f;

    private FixedJoystick fixedJoystick;
    private Rigidbody rigidBody;
    private Animator animationController;

    private bool isRunning = false;
    private bool isBusy = false;

    private Coroutine actionCoroutine;

    private void OnEnable()
    {
        Instance = this;

        fixedJoystick = FindFirstObjectByType<FixedJoystick>();
        rigidBody = GetComponent<Rigidbody>();
        animationController = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        if (fixedJoystick == null || rigidBody == null || animationController == null)
            return;

        if (isBusy)
        {
            rigidBody.linearVelocity = Vector3.zero;
            animationController.SetBool("runParam", false);
            isRunning = false;
            return;
        }

        float xVal = fixedJoystick.Horizontal;
        float yVal = fixedJoystick.Vertical;

        Vector3 movement = new Vector3(xVal, 0, yVal);
        rigidBody.linearVelocity = movement * speed;

        bool joystickIsMoving = Mathf.Abs(xVal) > 0.05f || Mathf.Abs(yVal) > 0.05f;

        if (joystickIsMoving)
        {
            transform.eulerAngles = new Vector3(
                transform.eulerAngles.x,
                Mathf.Atan2(xVal, yVal) * Mathf.Rad2Deg,
                transform.eulerAngles.z
            );

            if (!isRunning)
            {
                animationController.SetBool("runParam", true);
                isRunning = true;
            }
        }
        else
        {
            if (isRunning)
            {
                animationController.SetBool("runParam", false);
                isRunning = false;
            }
        }
    }

    public void PlayTaunt()
    {
        PlayAction("tauntParam", tauntDuration);
    }

    public void PlayAttack()
    {
        PlayAction("attackParam", attackDuration);
    }

    private void PlayAction(string boolName, float duration)
    {
        if (animationController == null)
            return;

        if (actionCoroutine != null)
            StopCoroutine(actionCoroutine);

        actionCoroutine = StartCoroutine(ActionRoutine(boolName, duration));
    }

    private IEnumerator ActionRoutine(string boolName, float duration)
    {
        isBusy = true;

        animationController.SetBool("runParam", false);
        animationController.SetBool("tauntParam", false);
        animationController.SetBool("attackParam", false);

        animationController.SetBool(boolName, true);

        yield return new WaitForSeconds(duration);

        animationController.SetBool(boolName, false);

        isBusy = false;
        actionCoroutine = null;
    }
}