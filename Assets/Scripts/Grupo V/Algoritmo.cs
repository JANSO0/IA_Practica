using Navigation.Interfaces;
using Navigation.World;
using UnityEngine;

public class Algoritmo : INavigationAlgorithm
{
    public enum Directions
    {
        None,
        Up,
        Right,
        Down,
        Left
    }

    private WorldInfo _world;
    private Directions _currentDirection = Directions.None;
    private int stepCount = 0;
    public void Initialize(WorldInfo worldInfo)
    {
        throw new System.NotImplementedException();
    }
    public CellInfo[] GetPath(CellInfo startNode, CellInfo targetNode)
    {
        throw new System.NotImplementedException();
    }

    
}
