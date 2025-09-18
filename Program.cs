class Program
{
    static object lockA = new object();
    static object lockB = new object();
    static void Main(string[] args)
    {
        Thread t1 = new Thread(Thread1);
        Thread t2 = new Thread(Thread2);

        t1.Start();
        t2.Start();

        t1.Join();
        t2.Join();

        Console.WriteLine("Proqram bitdi");
    }

    static void Thread1()
    {
        Monitor.Enter(lockA);
        try
        {
            Console.WriteLine(" Thread 1 Lock A");
            Thread.Sleep(1000);
            Monitor.Enter(lockB);
            try
            {
                Console.WriteLine(" Thread 1 Lock B");
            }
            finally
            {
                Monitor.Exit(lockB);
            }
        }
        finally
        {
            Monitor.Exit(lockA);
        }
    }
    static void Thread2()
    {
        Monitor.Enter(lockB);
        try
        {
            Console.WriteLine(" Thread 2 Lock B");

            Thread.Sleep(1000);
            Monitor.Enter(lockA);
            try
            {
                Console.WriteLine(" Thread 1 Lock A");

            }
            finally
            {
                Monitor.Exit(lockA);
            }
        }
        finally
        {
            Monitor.Exit(lockB);
        }
    }
}
