using System.Collections.Generic;
using UnityEngine;

// A class that spawns a series of game objects in rows and columns
public class Grid : MonoBehaviour
{
    // The tile prefab to spawn in the grid
    public GameObject tilePrefab;

    // The settings for where the tiles get spawned, and how many
    public int rows;
    public int columns;
    public float tileWidth;
    public float tileHeight;
    public Vector2 startPosition;

    List<Tile> tiles = new List<Tile>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                // For each row/column pair possible, spawn a tile at the calculated postion and add it to the tiles list
                Vector2 position = startPosition + new Vector2(j * tileWidth, i * tileHeight);
                GameObject tile = Instantiate(tilePrefab, position, Quaternion.identity, transform);
                tiles.Add(tile.GetComponent<Tile>());
            }
        }
    }

    // This is used by the SunSpawner script to 
    public Tile GetTileAtPosition(int x, int y)
    {
        // We store tiles in the list, one after the other, going along each row and then moving to the next row
        int index = y * columns + x;
        return tiles[index];
    }
}
