namespace ArraysCollections;

public class LinkedListOperations
{
    public void LinkedListOperationsExample()
    {
        LinkedList<int> values = new LinkedList<int>();
        values.AddLast(20);
        values.AddFirst(10);
        values.AddLast(40);
        LinkedListNode<int>? node = values.Find(20);
        if (node != null)
        {
            values.AddAfter(node, 30);
        }
        //values.AddAfter(20, 30);
        values.Remove(10);
        values.AddFirst(5);
        values.RemoveLast();
    }
}
