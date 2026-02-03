namespace Stack;

class Program
{
    static void Input(ArrayStack arrStack)
        {
            Console.WriteLine("Nhap cac so nguen Stack(o ket thuc): ");
            while (true)
            {
                Console.Write("Nhap so: ");
                if (!int.TryParse(Console.ReadLine(), out int x)) continue;
                if (x < 0) break;
                if (!arrStack.Push(x))
                {
                    Console.WriteLine("Stack da day!");
                }
                break;
            }
        }
        static void Output(ArrayStack arrStack)
        {
            while (!arrStack.IsEmpty())
            {
                arrStack.Pop(out int value);
                Console.WriteLine($"Gia tri lay ra: {value}");
            }
        }
        static void TestArrayStack()
        {
            ArrayStack arrStack = new ArrayStack(1000);
            Input(arrStack);
            if (arrStack.GetTop(out int outItem))
                Console.WriteLine("Phan tu dau tien trong Stack:{outItem}");
            else Console.WriteLine("Stack rong!");
            Console.WriteLine("Cac gia tri trong Stack:");
            Output(arrStack);
        }
        static void Input(ListStack listStack)
        {
            Console.WriteLine("Nhap cac gia tri Stack(o ket thuc): ");
            while (true)
            {
                int x = int.Parse(Console.ReadLine());
                if (x < 0) break;
                listStack.Push(x);
            }
        }
        static void Output(ListStack listStack)
        {
            while (!listStack.IsEmpty)
            {
                listStack.Pop(out int value);
                Console.WriteLine($"Gia tri lay ra: " + value);
            }
        }
    static void TestListStack()
    {
        ListStack listStack = new ListStack();
        Input(listStack);
        Console.WriteLine("Cac gia tri trong Stack:");
        Output(listStack);
    }
        static void TestQuickSort()
        {
            int[] arr = { 20, 5, 7, 1, 15, 3, 9 };
            QuickSort_Stack quick = new QuickSort_Stack(arr);
            Console.WriteLine("Mảng ban đầu:");
            quick.Print();
            quick.QuickSort();
            Console.WriteLine("Mảng sau khi QuickSort không đệ quy:");
            quick.Print();
        }
    static void Main(string[] args)
    {
        TestArrayStack();
        TestListStack();
        TestQuickSort();
    }
}
