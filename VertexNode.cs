#nullable disable
namespace UberSimulator
{
    class VertexNode
    {
        public int Id;
        public EdgeNode EdgesHead;
        public VertexNode Next;

        public VertexNode(int id)
        {
            Id = id;
            EdgesHead = null;
            Next = null;
        }
    }
}