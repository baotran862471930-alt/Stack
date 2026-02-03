namespace Stack;
class Doan
    {
        public int Left { get; set; }
        public int Right { get; set; }

        public Doan(int l, int r)
        {
            Left = l;
            Right = r;
        }
    }
    class NodeDoan
    {
        public Doan Data { get; set; }
        public NodeDoan Next { get; set; }

        public NodeDoan(Doan d)
        {
            Data = d;
            Next = null;
        }
    }
class StackDoan
{
        private NodeDoan top;
        public bool IsEmpty => top == null;
        public bool Push(Doan d)
        {
            NodeDoan p = new NodeDoan(d);
            p.Next = top;
            top = p;
            return true;
        }

    public bool Pop(out Doan d)
    {
        if (IsEmpty)
        {
            d = null;
            return false;
        }
        d = top.Data;
        top = top.Next;
        return true;
    }
    
}