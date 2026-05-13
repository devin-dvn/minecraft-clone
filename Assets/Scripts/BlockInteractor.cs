using UnityEngine;

public class BlockInteractor : MonoBehaviour
{
    public Camera playerCamera;

    public float reachDistance = 5f;

    public LayerMask blockMask;

    public GameObject blockPrefab;
    public GameObject blockOutline;

    void Start()
    {
        blockOutline.SetActive(false);
    }

    void Update()
    {
        HandleBlockInteraction();
    }

    void HandleBlockInteraction()
    {
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(
            ray,
            out hit,
            reachDistance,
            blockMask))
        {
            // BlockOutline
            blockOutline.SetActive(true);

            blockOutline.transform.position =
                hit.collider.transform.position;

            Debug.DrawRay(
                ray.origin,
                ray.direction * hit.distance,
                Color.red
            );

            if (Input.GetMouseButtonDown(0))
            {
                Destroy(hit.collider.gameObject);
            }

            if (Input.GetMouseButtonDown(1))
            {
                Vector3 placePosition =
                    hit.collider.transform.position +
                    hit.normal;

                Instantiate(
                    blockPrefab,
                    placePosition,
                    Quaternion.identity
                );
            }
        }
        else
        {
            blockOutline.SetActive(false);
        }
    }
}