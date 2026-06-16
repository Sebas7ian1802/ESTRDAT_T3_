#nullable disable
namespace UberSimulator
{
    class EdgeNode
    {
        public int DestVertex;
        public double Distance;
        public double Time;
        public EdgeNode Next;

        public EdgeNode(int dest, double dist, double time)
        {
            DestVertex = dest;
            Distance = dist;
            Time = time;
            Next = null;
        }
    }
}