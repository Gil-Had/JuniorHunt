using UnityEngine;

public class RoadScroller : MonoBehaviour
{
    public ObstacleGenerator obstacleGenerator;
    public RoadController controller; 

    private Material mat;
    private Vector2 offset;

    void Start()
    {
        mat = GetComponent<Renderer>().material;
        offset = Vector2.zero;
    }

    void Update()
    {
        if (controller != null && controller.StopBackground)
            return;

        float speed = obstacleGenerator.currentSpeed;
        offset.x += (speed * Time.deltaTime) / 7f;
        mat.mainTextureOffset = offset;
    }
}
