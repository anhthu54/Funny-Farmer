using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Direction
{
    Left,
    Up,
    Right,
    Down
}
public class Wall : MonoBehaviour
{
    [SerializeField] public Transform leftWall;
    [SerializeField] public Transform rightWall;
    [SerializeField] public Transform upWall;
    [SerializeField] public Transform downWall;

    public void SetWall(Direction direction, bool active)
    {
        Transform wall = null;
        switch (direction)
        {
            case Direction.Up:
                wall = upWall;
                break;
            case Direction.Left:
                wall = leftWall;
                break;
            case Direction.Right:
                wall = rightWall;
                break;
            case Direction.Down:
                wall = downWall;
                break;
        }
        if(wall != null)
        {
            wall.gameObject.SetActive(active);
            var col = wall.GetComponent<Collider>();
            if (col != null) col.enabled = active;
        }
    }
}


