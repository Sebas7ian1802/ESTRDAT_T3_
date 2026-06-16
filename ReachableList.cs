#nullable disable
namespace UberSimulator
{
    class ReachableList
    {
        public ReachableNode Head;

        public void AddOrUpdate(int id, double time)
        {
            ReachableNode c = Head;
            while (c != null)
            {
                if (c.VertexId == id) { if (time < c.MinTime) c.MinTime = time; return; }
                c = c.Next;
            }
            ReachableNode n = new ReachableNode(id, time);
            n.Next = Head;
            Head = n;
        }

        public double GetTime(int id)
        {
            ReachableNode c = Head;
            while (c != null) { if (c.VertexId == id) return c.MinTime; c = c.Next; }
            return -1;
        }
    }
}