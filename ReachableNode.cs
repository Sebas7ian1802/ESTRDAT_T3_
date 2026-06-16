#nullable disable
namespace UberSimulator
{
    class ReachableNode
    {
        public int VertexId;
        public double MinTime;
        public ReachableNode Next;

        public ReachableNode(int id, double t)
        {
            VertexId = id;
            MinTime = t;
            Next = null;
        }
    }
}