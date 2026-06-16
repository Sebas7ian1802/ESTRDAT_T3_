#nullable disable
namespace UberSimulator
{
    class CustomIntList
    {
        public CustomIntNode Head;

        public void Add(int val)
        {
            CustomIntNode n = new CustomIntNode(val);
            n.Next = Head;
            Head = n;
        }

        public bool Contains(int val)
        {
            CustomIntNode c = Head;
            while (c != null) { if (c.Value == val) return true; c = c.Next; }
            return false;
        }

        public void Remove(int val)
        {
            if (Head == null) return;
            if (Head.Value == val) { Head = Head.Next; return; }
            CustomIntNode c = Head;
            while (c.Next != null)
            {
                if (c.Next.Value == val) { c.Next = c.Next.Next; return; }
                c = c.Next;
            }
        }
    }
}