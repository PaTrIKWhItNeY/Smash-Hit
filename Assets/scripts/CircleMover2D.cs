/*
 * GameObject: 2D Circle Sprite
 * Required Dependencies: Transform (Automatically attached to all GameObjects)
 * Description: Moves a 2D Circle Sprite smoothly back and forth along a single axis (horizontal or vertical) from its starting position.
 * 
 * VERSION 1.3: Verified component setup for a 2D Circle Sprite and clarified Inspector settings.
 */

using UnityEngine;

public class CircleMover2D : MonoBehaviour
{
    [Header("Movement Settings")]
    // Enter the distance (in Unity units) the circle will travel from its starting position before turning around.
    [SerializeField] float moveDistance = 3.0f;

    // Enter how fast the circle moves back and forth. Higher numbers mean faster movement.
    [SerializeField] float moveSpeed = 2.0f;

    // Check this box in the Inspector to move up and down. Leave unchecked to move left and right.
    [SerializeField] bool moveVertically = false;

    // Stores the exact 2D coordinates where the circle begins when the game starts.
    Vector2 startPosition;

    // Start is called once before the first frame update
    void Start()
    {
        InitializeStartPosition();
    }

    // Update is called once per frame
    void Update()
    {
        MoveBackAndForth();
    }

    // Records the initial position of the GameObject so we have a center point to move around.
    void InitializeStartPosition()
    {
        // transform.position is a Vector3 (X, Y, Z); assigning it to a Vector2 automatically drops the Z axis.
        startPosition = transform.position;
    }

    // Calculates the new position along a wave and applies it to the GameObject.
    void MoveBackAndForth()
    {
        // Mathf.Sin creates a smooth wave between -1 and 1 over time. Multiplying by moveDistance scales that wave.
        float offset = Mathf.Sin(Time.time * moveSpeed) * moveDistance;

        // Check whether we should apply the offset to the Y axis (vertical) or X axis (horizontal).
        if (moveVertically)
        {
            // Keep the original X position, and add the wave offset to the starting Y position.
            transform.position = new Vector2(startPosition.x, startPosition.y + offset);
        }
        else
        {
            // Add the wave offset to the starting X position, and keep the original Y position.
            transform.position = new Vector2(startPosition.x + offset, startPosition.y);
        }
    }
}