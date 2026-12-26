namespace ArraysCollections;

public class LinkedListNodeExercises
{
    public void LinkedListNodeExample()
    {
        LinkedList<int> numbers = new LinkedList<int>();

        numbers.AddLast(10);
        numbers.AddLast(20);
        numbers.AddLast(30);

        LinkedListNode<int>? node = numbers.Find(20);

        if (node != null)
        {
            numbers.AddAfter(node, 25);
            numbers.AddBefore(node, 15);
        }

        foreach (int number in numbers)
        {
            Console.Write(number + " ");
        }
    }

}
