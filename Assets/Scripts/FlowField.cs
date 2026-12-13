using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class FlowField : MonoBehaviour
{
    //Init the Phyics
    [SerializeField]
    private Tilemap tileMap;
    [SerializeField]
    private Transform playerPOS;
    [SerializeField]
    private float wallRepulsion;
    //Private vars
    private BoundsInt bounds;
    private Vector2[,] flowDirection;
    private bool[,] visited;
    //Make a queue to remain reusable
    private Queue<Vector3Int> queue = new Queue<Vector3Int>();
    //Make the pointer int be guaranteed to make a build
    private Vector3Int lastPlayerCell = new Vector3Int(int.MinValue, int.MinValue, 0);
    //Cardinal check for neighbors
    private static readonly Vector3Int[] neighbors = {Vector3Int.up, Vector3Int.down, Vector3Int.left, 
        Vector3Int.right, new Vector3Int(1, 1, 0), 
        new Vector3Int(1, -1, 0), new Vector3Int(-1, 1, 0), new Vector3Int(-1, -1, 0)};
    private void Awake()
    {
        tileMap.CompressBounds();
        bounds = tileMap.cellBounds;
        flowDirection = new Vector2[bounds.size.x, bounds.size.y];
        visited = new bool[bounds.size.x, bounds.size.y];
    }
    // Update is called once per frame
    void Update()
    {
        if(playerPOS == null)
        {
            return;
        }
        //Get the current cell
        Vector3Int currCell = tileMap.WorldToCell(playerPOS.position);
        //If not the same, set as the such
        if(currCell != lastPlayerCell)
        {
            lastPlayerCell = currCell;
            BuildFlowField(currCell);
        }
    }
    private void BuildFlowField(Vector3Int targetCell)
    {
        //Clear the state
        System.Array.Clear(visited, 0, visited.Length);
        queue.Clear();
        int startX = targetCell.x - bounds.xMin;
        int startY = targetCell.y - bounds.yMin;
        if(startX < 0 || startX >= bounds.size.x || startY < 0 || startY >= bounds.size.y)
        {
            return;
        }
        //Seeding the Queue
        visited[startX, startY] = true;
        flowDirection[startX, startY] = Vector2.zero;
        queue.Enqueue(targetCell);
        //Running BFS loop
        while(queue.Count > 0 )
        {
            //Grab first tile
            Vector3Int curr = queue.Dequeue();
            //Loop through directions array
            foreach(Vector3Int offset in neighbors)
            {
                Vector3Int next = curr + offset;
                int nx = next.x - bounds.xMin;
                int ny = next.y - bounds.yMin;
                if(nx >= bounds.size.x || nx < 0 ||ny < 0 || ny >= bounds.size.y || visited[nx, ny] || tileMap.HasTile(next))
                {
                    //This is out of bounds, has been visited, or is a wall continue
                    continue;
                }
                //Diagonal check
                if(offset.x != 0 && offset.y != 0)
                {
                    //V3 Int for the X + y, check if Tile and if so continue
                    Vector3Int adjX = new Vector3Int(curr.x + offset.x, curr.y, 0);
                    Vector3Int adjY = new Vector3Int(curr.x, curr.y + offset.y, 0);
                    if(tileMap.HasTile(adjX) ||  tileMap.HasTile(adjY))
                    {
                        continue;
                    }
                }
                visited[nx, ny] = true;
                queue.Enqueue(next);
                //Adjust for a wall-bias to keep enemies away
                Vector2 direction = new Vector2(curr.x - next.x, curr.y - next.y);
                for(int i = 0; i < neighbors.Length; i++)
                {
                    //Close to wall
                    if(tileMap.HasTile(next + neighbors[i]))
                    {
                        //Adjust the dir with wall repulsion
                        direction -= new Vector2(neighbors[i].x, neighbors[i].y) * wallRepulsion;
                    }
                }
                flowDirection[nx, ny] = direction.normalized;
            }
        }
    }
    public Vector2 GetDirection(Vector2 worldPOS)
    {
        Vector3Int cell = tileMap.WorldToCell(worldPOS);
        int ix = cell.x - bounds.xMin;
        int iy = cell.y - bounds.yMin;
        if (ix >= 0 && iy >= 0 && ix < bounds.size.x && iy < bounds.size.y)
        {
            return flowDirection[ix, iy];
        }
        else
        {
            return Vector2.zero;
        }
    }
}
