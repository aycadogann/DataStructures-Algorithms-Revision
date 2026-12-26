namespace ArraysCollections;

public class QueueExercises
{
    public void QueueExample()
    {
        Queue<string> customers = new Queue<string>();

        customers.Enqueue("Ayca");
        customers.Enqueue("Deniz");
        customers.Enqueue("Ece");

        Console.WriteLine(customers.Dequeue());

        customers.Enqueue("Mert");

        Console.WriteLine(customers.Peek());
        Console.WriteLine(customers.Count);
    }
}
