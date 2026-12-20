namespace ArraysCollections;

public class ArrayExercises
{
    public void ArrayExample()
    {
        int[] numbers = { 10, 20, 30, 40, 50 };

        numbers[1] = numbers[3];
        numbers[3] = numbers[0];

        foreach (int number in numbers)
        {
            Console.Write(number + " ");
        }
    }
}
