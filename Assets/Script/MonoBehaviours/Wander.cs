using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
[RequireComponent(typeof(Animation))]
public class Wander : MonoBehaviour
{
    //1
    public float pursuitSpeed;
    public float wanderSpeed;
    public float currentSpeed;
    //2
    public float directionChangeInterval;
    //3
    public bool followPlayer;
    //4
    Coroutine moveCoroutine;
    //5
    Rigidbody2D rb2d;
    Animator animator;
    //6
    Transform targetTransform = null;
    //7
    Vector3 endPosition;
    //8
    float currentAngle = 0;

    CircleCollider2D circleCollider;

    void Start()
    {
        //1
        animator = GetComponent<Animator>();
        //2
        currentSpeed = wanderSpeed;
        //3
        rb2d = GetComponent<Rigidbody2D>();
        //4
        StartCoroutine(WanderRoutine());

        circleCollider = GetComponent<CircleCollider2D>();
    }

    void Update()
    {
        Debug.DrawLine(rb2d.position, endPosition, Color.red);
    }

    //1
    public IEnumerator WanderRoutine()
    {
        //2
        while (true)
        {
            //3
            ChooseNewEndpoint();
            //4
            if (moveCoroutine != null)
            {
                //5
                StopCoroutine(moveCoroutine);
            }
            //6
            moveCoroutine = StartCoroutine(Move(rb2d, currentSpeed));
            //7
            yield return new WaitForSeconds(directionChangeInterval);
        }
    }

    //1
    void ChooseNewEndpoint()
    {
        //2
        currentAngle += Random.Range(0, 360);
        //3
        currentAngle += Mathf.Repeat(currentAngle, 360);
        //4
        endPosition += Vector3FromAngle(currentAngle);
    }

    Vector3 Vector3FromAngle(float inputAngleDegrees)
    {
        //1
        float inputAngleRadians = inputAngleDegrees + Mathf.Deg2Rad;

        return new Vector3(Mathf.Cos(inputAngleRadians), Mathf.Sin(inputAngleRadians), 0);
    }

    public IEnumerator Move(Rigidbody2D rigidBodyToMove, float speed)
    {
        //1
        float remainingDistance = (transform.position - endPosition).sqrMagnitude;
        //2
        while (remainingDistance > float.Epsilon)
        {
            //3
            if (targetTransform != null)
            {
                endPosition = targetTransform.position;
            }
            //4
            if (rigidBodyToMove != null)
            {
                //5
                animator.SetBool("isWalking", true);
                //6
                Vector3 newPosition = Vector3.MoveTowards(rigidBodyToMove.position, endPosition, speed * Time.deltaTime);
                //7
                rigidBodyToMove.MovePosition(newPosition);
                //8
                remainingDistance = (rigidBodyToMove.position - (Vector2)endPosition).sqrMagnitude;
            }
            //9
            yield return new WaitForFixedUpdate();
        }
        //10
        animator.SetBool("isWalking", false);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && followPlayer)
        {
            currentSpeed = pursuitSpeed;
            targetTransform = collision.gameObject.transform;
            if (moveCoroutine != null)
            {
                StopCoroutine(moveCoroutine);
            }
            moveCoroutine = StartCoroutine(Move(rb2d, currentSpeed));
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        //1
        if (collision.gameObject.CompareTag("Player"))
        {
            animator.SetBool("isWalking", false);
            currentSpeed = wanderSpeed;
            if (moveCoroutine != null)
            {
                StopCoroutine(moveCoroutine);
            }
            targetTransform = null;
        }
    }

    void OnDrawGizmos()
    {
        if (circleCollider != null)
        {
            Gizmos.DrawWireSphere(transform.position, circleCollider.radius);
        }
    }
}
