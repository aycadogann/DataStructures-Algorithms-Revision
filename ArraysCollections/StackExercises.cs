namespace ArraysCollections;

public class StackExercises
{
    public void StackExample()
    {
        Stack<int> numbers = new Stack<int>();

        numbers.Push(10);
        numbers.Push(20);
        numbers.Push(30);

        Console.WriteLine(numbers.Pop());

        numbers.Push(40);

        Console.WriteLine(numbers.Peek());
        Console.WriteLine(numbers.Pop());
        Console.WriteLine(numbers.Count);
    }
}
