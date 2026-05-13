using UnityEngine;

public class ViewModelAnimator : MonoBehaviour
{
    public float swingSpeed = 0.001f;

    public float swingAngle = 90f;

    int swing_state = 0;
    private Vector3 idleLocalPosition;
    private Vector3 attackLocalPosition;
    private Quaternion initialRotation;
    private Quaternion targetRotation;
    private Quaternion targetMinRotation;


    void Start()
    {
        initialRotation = transform.localRotation;
        idleLocalPosition = transform.localPosition;
        attackLocalPosition = new Vector3(0.4f,-0.25f, 0.75f);

        //targetRotation = initialRotation;

        targetRotation =
            initialRotation *
            Quaternion.Euler(-swingAngle, 0f, 0f);
        targetMinRotation =
            initialRotation *
            Quaternion.Euler(90f, -30f, 0f);
    }

    void Update()
    {
        Debug.Log(swing_state);
        if (Input.GetMouseButtonDown(0) && swing_state == 0)
        {
            swing_state = 1;
            transform.localPosition = attackLocalPosition;
        }

        if (swing_state == 1)
        {
            transform.localRotation =
                Quaternion.Lerp(
                    transform.localRotation,
                    targetRotation,
                    3*swingSpeed * Time.deltaTime
                );
            //transform.localRotation = targetRotation;

            if (Quaternion.Angle(
            transform.localRotation,
            targetRotation) < 0.1f)
            {
                swing_state = 2;
            }
        }
        else if (swing_state == 2)
        {
            transform.localRotation =
                Quaternion.Lerp(
                    transform.localRotation,
                    targetMinRotation,
                    swingSpeed * Time.deltaTime
                );

            if (Quaternion.Angle(
            transform.localRotation,
            targetMinRotation) < 0.1f)
            {
                swing_state = 0;
            }
        }
        else if (swing_state == 0)
        {
            transform.localRotation = initialRotation;
            transform.localPosition = idleLocalPosition;
        }

    }
}
