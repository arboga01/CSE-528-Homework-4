using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    private Rigidbody2D rb;

    [Header("Mining Settings")]
    public Tilemap levelTilemap; // Drag your Tilemap here in the Inspector

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 1. BASIC MOVEMENT
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.Space) && Mathf.Abs(rb.linearVelocity.y) < 0.01f)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        // 2. MINING LOGIC
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3Int tilePos = levelTilemap.WorldToCell(mousePos);

            if (levelTilemap.HasTile(tilePos))
            {
                TileBase clickedTile = levelTilemap.GetTile(tilePos);

                // Logic check: Only break if the tile name isn't 'Stone'
                // Tip: Check your Palette to see what your tiles are named!
                if (clickedTile.name != "StoneBricks")
                {
                    levelTilemap.SetTile(tilePos, null);
                    Debug.Log("Broke: " + clickedTile.name);
                }
                else
                {
                    Debug.Log("Stone is too hard!");
                }
            }
        }
    }
}

