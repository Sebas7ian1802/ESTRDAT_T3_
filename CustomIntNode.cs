#nullable disable
namespace UberSimulator
{
    class CustomIntNode
    {
        public int Value;
        public CustomIntNode Next;

        public CustomIntNode(int v)
        {
            Value = v;
            Next = null;
        }
    }
}