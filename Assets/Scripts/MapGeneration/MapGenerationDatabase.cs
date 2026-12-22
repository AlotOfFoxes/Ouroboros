using System.Collections.Generic;

public class MapGenerationDatabase
{
   public Dictionary<int , GenData> GenDatabase = new Dictionary<int, GenData>()
   {
       { 0 , new GenData("Cave_0", 52, 30, 4)},
       { 1 , new GenData("Cave_1", 52, 30, 4)},
       { 2 , new GenData("Cave_2", 52, 30, 4)},
       { 3 , new GenData("Mine_0", 52, 52, 3)},
       { 4 , new GenData("Mine_1", 52, 52, 3)}
   };




   
}