namespace _13_Day_9
{
    class Queue<T>
    {
        T[] arr;
        int front;
        int rear;

        public Queue(int size)
        {
            arr = new T[size];
            front = rear = -1;
        }

        public void Enqueue(T item)
        {
            if(!IsFull())
            {
               arr[++rear] = item;
            }
            else
            {
                throw new Exception("Queue Is Full..");
            }
           
        }

        public T Dequeue()
        {
            if(!IsEmpty())
            {
                return arr[++front];
            }
            else 
            {
                throw new Exception("Queue Is Empty ..");
            }
            
        }
        public bool IsEmpty()
        {
            return front == rear;
        }
        public bool IsFull()
        {
            return rear == arr.Length-1;
        }


    }
    internal class Program
    {
        static void Main(string[] args)
        {
         
            Queue<int> queue1 = new Queue<int>(5);
            Queue<float> queue2 = new Queue<float>(5);
            Queue<double> queue3 = new Queue<double>(5);
            Queue<string> queue4 = new Queue<string>(5);

            queue1.Enqueue(1);
            queue1.Enqueue(2);
            queue1.Enqueue(3);

            queue2.Enqueue(1.5f);
            queue2.Enqueue(2.3f);
            queue2.Enqueue(4.1f);

            queue4.Enqueue("Ahmed");
            queue4.Enqueue("Ali");
            queue4.Enqueue("Mohamed");
    

            while (!queue4.IsEmpty())
            {
                Console.WriteLine(queue4.Dequeue());
            }




        }
    }
}
