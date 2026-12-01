using System.Collections.Generic;
using UnityEngine;

public static class RTO_Pathfinding // changed to static to allow easy access to pathfinding methods without
                                    // needing to create instances of the class
{
    private static Vector2Int[] directions =
        {
            // array containing 4 directions for pathfinding. using manhattan distance heuristic. 
            // creating array so i can loop through it later instead of writing out each direction
            // individually, simplifying the checking process

            new Vector2Int(0, 1), // up
            new Vector2Int(0, -1), // down
            new Vector2Int(1, 0), // right
            new Vector2Int(-1, 0) // left
        };

    // manhattan distance heuristic function for A* pathfinding. calculates the distance between two points on a grid, 
    // informed by GeeksforGeeks (2026) and Brilliant (n.d.)
    private static int CalculateH(
        Vector2Int current, // h = (Xstart - X destination) + (Ystart - Y destination) 
        Vector2Int goal)
    {
        return Mathf.Abs(current.x - goal.x) + Mathf.Abs(current.y - goal.y); 
        // returns the sum of the absolute differences between the x and y coordinates of the current and goal positions
    }
    // i'm using Mathf.Abs as it converts negative numbers to positive, as i am calculating distance rather than direction. 
 
}
 