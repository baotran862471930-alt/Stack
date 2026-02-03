namespace Stack;
public class QuickSort_Stack
{
    public int[] A;
        public int n;

        public QuickSort_Stack(int[] arr)
        {
            A = arr;
            n = arr.Length;
        }

        private int Partition(int left, int right)
        {
            int pivot = A[right];
            int i = left - 1;
            for (int j = left; j < right; j++)
            {
                if (A[j] <= pivot)
                {
                    i++;
                    (A[i], A[j]) = (A[j], A[i]);
                }
            }
            (A[i + 1], A[right]) = (A[right], A[i + 1]);
            return i + 1;
        }

        public void QuickSort()
        {
            StackDoan stack = new StackDoan();
            stack.Push(new Doan(0, n - 1));

            while (!stack.IsEmpty)
            {
                stack.Pop(out Doan d);
                int left = d.Left;
                int right = d.Right;

                if (left < right)
                {
                    int p = Partition(left, right);
                    if (p - 1 > left) stack.Push(new Doan(left, p - 1));
                    if (p + 1 < right) stack.Push(new Doan(p + 1, right));
                }
            }
        }

        public void Print()
        {
            foreach (var x in A)
                Console.Write(x + " ");
            Console.WriteLine();
        }
    
}