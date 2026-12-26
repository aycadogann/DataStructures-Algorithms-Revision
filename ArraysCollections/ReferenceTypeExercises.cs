namespace ArraysCollections;

public class ReferenceTypeExercises
{
    public void ReferenceTypeExample()
    {
        List<int> first = new List<int>()
            {
                10, 20, 30
            };

        List<int> second = first;

        second.Add(40);
        second[0] = 100;

        foreach (int number in first)
        {
            Console.Write(number + " ");
        }
    }
}
