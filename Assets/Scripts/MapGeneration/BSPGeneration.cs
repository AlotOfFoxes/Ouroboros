using Unity.VisualScripting;
using UnityEngine;








public class BSPGeneration
{

    public void GenerateAreas(int iterations, BSPnodes rootNode)
    {
        BSPnodes node = rootNode;
        int iteration = iterations;

        if (iterations != 0)
        {

            int width = node.area.endPosition.x - node.area.startPosition.x;
            int height = node.area.endPosition.y - node.area.startPosition.y;


            int minPartitionWidth = 12;
            int minPartitionHeight = 10;

            bool canSplitX = width >= minPartitionWidth * 2;
            bool canSplitY = height >= minPartitionHeight * 2;

            if (canSplitX || canSplitY)
            {
                int coinFlip = 0;

                if (canSplitX && canSplitY)
                {
                    coinFlip = UnityEngine.Random.Range(1, 3);
                }
                else if (canSplitX)
                {
                    coinFlip = 1;
                }
                else if (canSplitY)
                {
                    coinFlip = 2;
                }
                switch (coinFlip)
                {
                    case 1:
                        {
                            int splitX = UnityEngine.Random.Range(node.area.startPosition.x + minPartitionWidth, node.area.endPosition.x - minPartitionHeight + 1);
                            Vector3Int areaAStart = node.area.startPosition;
                            Vector3Int areaAEnd = new Vector3Int(splitX, node.area.endPosition.y, 0);

                            Vector3Int areaBStart = new Vector3Int(splitX, node.area.startPosition.y, 0);
                            Vector3Int areaBEnd = node.area.endPosition;


                            node.childrenRight = new BSPnodes(new Area(areaAStart, areaAEnd));
                            node.childrenLeft = new BSPnodes(new Area(areaBStart, areaBEnd));

                            break;
                        }
                    case 2:
                        {
                            int splitY = UnityEngine.Random.Range(node.area.startPosition.y + minPartitionHeight, node.area.endPosition.y - minPartitionHeight + 1);
                            Vector3Int areaAStart = node.area.startPosition;
                            Vector3Int areaAEnd = new Vector3Int(node.area.endPosition.x, splitY, 0);

                            Vector3Int areaBStart = new Vector3Int(node.area.startPosition.x, splitY, 0);
                            Vector3Int areaBEnd = node.area.endPosition;

                            node.childrenRight = new BSPnodes(new Area(areaAStart, areaAEnd));
                            node.childrenLeft = new BSPnodes(new Area(areaBStart, areaBEnd));


                            break;
                        }


                }
                GenerateAreas(iteration - 1, node.childrenRight);
                GenerateAreas(iteration - 1, node.childrenLeft);
            }
        }
    }
}