using UnityEngine;

public class CameraMovement : MonoBehaviour
{

    [SerializeField] private BoxCollider2D camBounds;
    public float moveSpeed = 5f;
    public bool canMove = false;
    public float dragSpeed = 1f;
    public float edgeScrollSpeed = 5f;
    public int edgeSize = 10;

    public float zoomSpeed = 5f;
    public float minZoom = 2f;
    public float maxZoom = 20f;

    public float smoothTime = 0.1f;
    

    private Vector3 dragOrigin;
    private bool isDragging = false;
    private Camera cam;

    private Vector3 currentVelocity = Vector3.zero;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if(canMove)
        {
            HandleMouseDrag();
            HandleEdgeScroll();
            HandleZoom();
            ClampCamera();


        }
        
    }

    void HandleMouseDrag()
    {
        if (Input.GetMouseButtonDown(0))
        {
            dragOrigin = cam.ScreenToWorldPoint(Input.mousePosition);
            isDragging = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        if (isDragging)
        {
            Vector3 currentPos = cam.ScreenToWorldPoint(Input.mousePosition);
            Vector3 difference = dragOrigin - currentPos;
            transform.position += difference * dragSpeed;
        }
    }

  

    void HandleEdgeScroll()
    {
        Vector3 move = Vector3.zero;
        Vector3 mousePos = Input.mousePosition;

        if (mousePos.x >= Screen.width - edgeSize) move.x += 1;
        if (mousePos.x <= edgeSize) move.x -= 1;
        if (mousePos.y >= Screen.height - edgeSize) move.y += 1;
        if (mousePos.y <= edgeSize) move.y -= 1;

        if (move != Vector3.zero)
            transform.position += move.normalized * edgeScrollSpeed * Time.deltaTime;
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            cam.orthographicSize -= scroll * zoomSpeed;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
        }
    }

    private void ClampCamera()
    {
        float cameraHeight = cam.orthographicSize;

        float cameraWidth = cameraHeight * cam.aspect;

        Bounds bounds = camBounds.bounds;

        float minX = bounds.min.x + cameraWidth;
        float maxX = bounds.max.x - cameraWidth;

        float minY = bounds.min.y + cameraHeight;
        float maxY = bounds.max.y - cameraHeight;


        float x = minX > maxX ? bounds.center.x : Mathf.Clamp(transform.position.x, minX, maxX);

        float y = minY > maxY ? bounds.center.y :Mathf.Clamp(transform.position.y,minY, maxY);

        transform.position = new Vector3(x,y,transform.position.z);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if((collision.CompareTag("Ally") || collision.CompareTag("Enemy")) && cam.orthographicSize == minZoom)
        {
            collision.gameObject.GetComponent<AudioSource>().mute = false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ally") || collision.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<AudioSource>().mute = true;
        }
    }
}