using UnityEngine;

public class ScreenBorders : MonoBehaviour
{
    public float thickness = 1.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Camera cam = Camera.main;
        float h = cam.orthographicSize;
        float w = h * cam.aspect;
        Vector2 c = cam.transform.position;

        CreateWall("Top", new Vector2(c.x, c.y + h + thickness / 2), new Vector2(w * 2 + thickness * 2, thickness));
        CreateWall("Bottom", new Vector2(c.x, c.y - h - thickness / 2), new Vector2(w * 2 + thickness * 2, thickness));
        CreateWall("Left", new Vector2(c.x - w - thickness / 2, c.y), new Vector2(thickness, h * 2 + thickness * 2));
        CreateWall("Right", new Vector2(c.x + w + thickness / 2, c.y), new Vector2(thickness, h * 2 + thickness * 2));
    }
    void CreateWall(string wallName, Vector2 position, Vector2 size)
    {
        GameObject wall = new GameObject(wallName);
        wall.transform.SetParent(transform);
        wall.transform.position = position;
        wall.AddComponent<BoxCollider2D>().size = size;
      }
}
