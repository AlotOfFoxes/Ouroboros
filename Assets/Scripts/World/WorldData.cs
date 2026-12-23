public class WorldData
{
    public DungeonGenerator dungeonGenerator;
    public Map[] floors = new Map[5];

    public WorldData(DungeonGenerator dungeonGenerator)
    {
        this.dungeonGenerator = dungeonGenerator;
    }

    private Map GenerateFloor(int depth)
    {
        return dungeonGenerator.GenerateDungeon(depth);
    }

    public void CreateFloor(int depth)
    {
        floors[depth] = GenerateFloor(depth);
    }
}