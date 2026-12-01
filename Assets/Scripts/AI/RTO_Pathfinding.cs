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

    
    private class Cell // setting to private as this is specific to pathfinding and doesnt need to be accessed elsewhere.
    {
        // get the coordinates of the parent cell, which is used to trace back the path once the goal is reached
        public int parentX, parentZ;

        // evaluate the cost of the cell, which is used to determine the best path to take
        public int f, g, h;

        // initialise an unexplored cell
        public Cell() // constructor, set to public so it can be accessed from outside the class, but still private to the pathfinding class
        {
            parentX = -1; // set to -1 to indicate that the cell has no parent yet, as it has not been explored
            parentZ = -1;

            f = int.MaxValue;
            g = int.MaxValue; // GeeksforGeeks uses double.MaxValue. im using unity's int.MaxValue as it is more appropriate for my use case,
                              // as i am using integers for the grid coordinates and costs. setting to max value to ensure that any valid path
                              // will have a lower cost than the initial value, allowing the algorithm to find the optimal path. 
            h = int.MaxValue;
        }
    }
}
 