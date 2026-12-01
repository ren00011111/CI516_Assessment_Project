using UnityEngine;



public class RTO_LevelManager : MonoBehaviour
{
    [Header("Terrain Settings")] // storing inside level manager to keep cohesive and easy to manage

    [SerializeField] // refer to the tile prefab
    private GameObject tilePrefab;

    [SerializeField]
    private Material[] terrainMaterials;

    // level map for the terrain types, where each number corresponds to a terrain type.
    // level will be built from array
    private int[,] levelMap =
{
    {3,3,3,3,3,3,3,3,3,3},
    {3,2,2,2,3,3,2,2,2,3},
    {3,2,0,0,3,3,0,0,2,3},
    {3,2,0,0,3,3,0,0,2,3},
    {3,2,0,0,3,3,0,0,2,3},
    {3,2,1,1,3,3,1,1,2,3},
    {3,2,0,0,3,3,0,0,2,3},
    {3,2,0,0,3,3,0,0,2,3},
    {3,2,2,2,3,3,2,2,2,3},
    {3,3,3,3,3,3,3,3,3,3}
};
    private GameObject[,] spawnedTiles; 
    // generate the level based on the level map
    public void GenerateLevel()
    {
        int height = levelMap.GetLength(0); // height of the level map (number of rows)
        int width = levelMap.GetLength(1); // width of the level map (number of columns)

        spawnedTiles = new GameObject[height, width]; // create new array to store the spawned tiles

        for (int z = 0; z < height; z++) // for each row in the level map, iterate through 
        {
            for (int x = 0; x < width; x++) //  for each column in the level map, iterate through
            {
                Vector3 position = new Vector3(x, 0, z); // calculate the position of the tile based on its x and z coordinates

                // spawn a copy of the tile prefab at the calculated position
                GameObject tile = Instantiate( 
                    tilePrefab, 
                    position,
                    Quaternion.identity, // rotation 
                    transform // set the level manager as the parent of the spawned tile
                );

                int terrainID = levelMap[z, x]; // get the terrain ID from the level map

                tile.GetComponent<Renderer>().sharedMaterial = // assign corresponding material 
                    terrainMaterials[terrainID];

                spawnedTiles[z, x] = tile; // store the spawned tile in spawnedTiles

                tile.name = $"Tile_{x}_{z}"; // rename using X and Z coords
            }
        }
    }

    // allowing pathfinding to access tiles and check if accessible (walkable or not)

    // first, checking if tile is actually inside the grid
    public bool IsInsideGrid(int x, int z) 
    {
        return x >= 0 && // check if x is greater than or equal to 0. AND, must all be true to return true  
               x < levelMap.GetLength(1) && // is x less than the width of map (columns)
               z >= 0 && // same for z, check if greater than or equal to 0
               z < levelMap.GetLength(0); // is z less than the height of map (rows)
        // returning false if not 
    }

    // then, for the tiles that are inside the grid, are they actually walkable?
    public bool IsWalkable(int x, int z)
    {
        if (!IsInsideGrid(x, z))
        {
            return false;
        }

        if (levelMap[z, x] == (int)TerrainTypeEnum.Water)
        {
            return false;
        }

        return true;
    }
    // for now, i have no obstacles. only water is unwalkable (4), or of course if the tile is outside the grid.
    // i can add obstacles later, adding a value into the level map array, then add a check for that value here
}

