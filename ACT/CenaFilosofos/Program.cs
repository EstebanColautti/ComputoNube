using System;
using System.Threading;

class Fork
{
    public int Id { get; }
    public object LockObject { get; } = new object();

    public Fork(int id)
    {
        Id = id;
    }
}

class Philosopher
{
    private readonly int id;
    private readonly Fork leftFork;
    private readonly Fork rightFork;

    public Philosopher(int id, Fork leftFork, Fork rightFork)
    {
        this.id = id;
        this.leftFork = leftFork;
        this.rightFork = rightFork;
    }

    public void Eat()
    {
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Filosofo {id} esta pensando.");
            Thread.Sleep(500);

            if (id == 4)
            {
                lock (rightFork.LockObject)
                {
                    lock (leftFork.LockObject)
                    {
                        Console.WriteLine($"Filosofo {id} esta comiendo.");
                        Thread.Sleep(500);
                    }
                }
            }
            else
            {
                lock (leftFork.LockObject)
                {
                    lock (rightFork.LockObject)
                    {
                        Console.WriteLine($"Filosofo {id} esta comiendo.");
                        Thread.Sleep(500);
                    }
                }
            }
        }

        Console.WriteLine($"Filosofo {id} termino de comer.");
    }
}

class App
{
    static void Main()
    {
        const int count = 5;

        Fork[] forks = new Fork[count];
        Philosopher[] philosophers = new Philosopher[count];
        Thread[] threads = new Thread[count];

        for (int i = 0; i < count; i++)
            forks[i] = new Fork(i);

        for (int i = 0; i < count; i++)
        {
            philosophers[i] = new Philosopher(
                i,
                forks[i],
                forks[(i + 1) % count]
            );

            threads[i] = new Thread(philosophers[i].Eat);
            threads[i].Start();
        }

        foreach (Thread thread in threads)
            thread.Join();

        Console.WriteLine("Todos los filosofos terminaron.");
    }
}
