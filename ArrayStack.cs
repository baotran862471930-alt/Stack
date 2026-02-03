namespace Stack;
public class ArrayStack
{
        private int[] stkArray;   //mảng chứa các phần tử
        private int stkMax;      //số phần tử tối đa
        private int stkTop;      //vị trí đỉnh Stack

        public int[] StkArray { get {return stkArray;} set {stkArray = value; }}
        public int StkMax { get {return stkMax;} set {stkMax = value; }}
        public int StkTop { get { return stkTop; } set { stkTop = value; } }

        public ArrayStack(int max = 0)
        {
            stkMax = max;
            stkArray = new int[max];
            stkTop = -1;
        }
        public bool IsEmpty()
        {
            if(stkTop == -1)
                return true;
            return false;
        }
        public bool IsFull() 
        { 
            if (stkTop == stkMax - 1)
               return true;
            return false;
        }
        public bool Push(int x)
        {
            if(stkTop==stkMax-1)
                return false;
            else
            {
                stkTop++;
                stkArray[stkTop] = x;
                return true;
            }
        }
        public bool Pop(out int outItem)
        {
            outItem = 0;
            if (stkTop == -1)
                return false;
            else
            {
                outItem = stkArray[stkTop];
                stkTop--;
                return true;
            }
        }
        public bool GetTop(out int outItem)
        {
            outItem=0;
            if(IsEmpty())
                return false;
           outItem = stkArray[stkTop];
            return true;
        }
    
}