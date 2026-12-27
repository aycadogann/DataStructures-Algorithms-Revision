LinkedList<int> numbers = new LinkedList<int>();

numbers.AddLast(10);
numbers.AddLast(20);
numbers.AddLast(30);

LinkedListNode<int>? node = numbers.Find(20);

if (node != null)             10-15-20-25- 30
{
    numbers.AddAfter(node, 25);
    numbers.AddBefore(node, 15);
}

foreach (int number in numbers)
{
    Console.Write(number + " ");
}


**Benim cevabım** * 10 15 20 25 30  Find() işleminin zaman karmaıklığı O(n)*
**Doğru cevap** * 10 15 20 25 30 Find: O(n)*