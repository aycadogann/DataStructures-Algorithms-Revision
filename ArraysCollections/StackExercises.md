Stack<int> numbers = new Stack<int>();  LIFO

numbers.Push(10);
numbers.Push(20);
numbers.Push(30);

Console.WriteLine(numbers.Pop());

numbers.Push(40);

Console.WriteLine(numbers.Peek());
Console.WriteLine(numbers.Pop());
Console.WriteLine(numbers.Count);

**Benim cevabım** *numbers.Pop() = 30 numbers.Peek() = 40  numbers.Pop() = ?    numbers.Count = 3  Kuyruğun son hali: 10-20-40*
**Doğru cevap** *numbers.Pop() = 30  numbers.Peek() = 40  numbers.Pop() = 40   numbers.Count = 2 Kuyruğun son hali: 10-20*