namespace Stack;
public class ListStack
   {
        Node top;
        internal Node Top { get { return top; } set { top = value; } }
        public ListStack()
        {
            top = null;
        }
       
        public bool IsEmpty => top == null;

        public bool Push(int x)
        {
            Node p =new Node();
            p.Next = top;
            top = p;
            return true;
        }
        public bool Pop(out int outItem)
        {
            outItem = 0;
            if (IsEmpty)
                return false;
            else
            {
                outItem = top.Data;
                top=top.Next;
                return true;
            }
        }
        public bool GetTop(out int outItem)
        {
            outItem = 0;
            if (IsEmpty)
                return false;
            outItem = top.Data;
            return true;
        }
    }