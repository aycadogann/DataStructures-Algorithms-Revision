namespace ArraysCollections;

public class LinkedListExercises
{
    public void LinkedListExample()
    {
        LinkedList<int> numbers = new LinkedList<int>();

        numbers.AddFirst(10);
        numbers.AddLast(20);
        numbers.AddFirst(5);
        numbers.AddLast(30);

        numbers.Remove(20);

        foreach (int number in numbers)
        {
            Console.Write(number + " ");
        }
    }
}
